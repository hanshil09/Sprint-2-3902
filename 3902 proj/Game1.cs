
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ArmadilloGame.Collisions;
using ArmadilloGame.Controllers;
using ArmadilloGame.Core;
using ArmadilloGame.Entities;
using ArmadilloGame.Factories;
using ArmadilloGame.Interfaces;
using ArmadilloGame.Sprites;
using ArmadilloGame.States;
using ArmadilloGame.UI;
using ArmadilloGame.Rendering;

namespace ArmadilloGame
{
    internal class Game1 : Game, IPlayerHost
    {
        // Screen configuration
        private const int ScreenWidth = 960;
        private const int ScreenHeight = 540;
        private const int WindowWidth = 1280;
        private const int WindowHeight = 720;
        private const double DoorCooldownDurationMs = 600;

        // Window titles
        private const string MenuTitle = "Armadillo - Press Enter to Start";
        private const string GameplayTitle =
            "Armadillo - A/D Move, W/SPACE Jump, SHIFT Ball, 1-4 Weapon, Click Fire, C/V Items, Tab Map, ` Dev";

        // UI and screen colors
        private static readonly Color MenuColor = new(48, 22, 19);
        private static readonly Color GameplayColor = new(42, 55, 70);

        // Graphics
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private RenderTarget2D sceneTarget;

        private Texture2D backgroundTexture;
        private Texture2D titleTexture;

        private ShadowRenderer shadowRenderer;
        private FilmGrainRenderer gameplayFilmGrain;
        private BackgroundRenderer backgroundRenderer;
        private CloudRenderer cloudRenderer;
        private MazeFogRenderer mazeFogRenderer;
        private WeaponUnlockPopup weaponUnlockPopup;

        // Game states
        private GameState gameState;
        private IGameState currentState;

        private TitleScreenState titleScreenState;
        private MenuState menuState;
        private OutfitSelection outfits;
        private GameplayState gameplayState;
        private MapState mapState;
        private SelfieState selfieState;
        private GalleryState galleryState;
        private VictoryState victoryState;
        private bool galleryFromVictory;
        private SelfieSpriteFactory selfieSprites;
        private SelfiePose victoryPose;
        private RespawnState respawnState;
        private BossIntroState bossIntroState;
        private readonly Camera2D bossIntroCamera = new Camera2D(ScreenWidth, ScreenHeight);
        private Point bossIntroFocus;
        private bool bossIntroSeen;
        private CampRenderer campRenderer;
        private readonly CheckpointManager checkpoints = new();
        private readonly EnergonAutopilot autopilot = new();
        private IController autopilotSystemController;

        // Gameplay systems
        private readonly RoomFactory roomFactory = new(
            "Content/Levels/hub-00.room",
            "Content/Levels/desert-01.room",
            "Content/Levels/laboratory-02.room",
            "Content/Levels/stone-03.room",
            "Content/Levels/metal-04.room",
            "Content/Levels/crates-05.room",
            "Content/Levels/hazards-06.room",
            "Content/Levels/fortress-07.room");

        private CollisionManager collisionManager;
        private RoomManager roomManager;
        private Camera2D camera;
        private readonly DoorReentryGuard doorReentryGuard = new();

        private IPlayer player;
        private Door pendingDoor;

        private readonly WeaponSelection weapons = new();
        private ShotgunAbility shotgun;
        private BarrelStorm barrelStorm;
        private readonly GameAudio audio = new();
        private readonly LockedDoorSoundCooldown lockedDoorSoundCooldown = new();

        // Controllers
        private IController gameplayController;
        private IController devController;
        private IController selfieShortcut;

        // UI
        private ControlsOverlay controlsOverlay;
        private PlayerHud playerHud;
        private AimPreview aimPreview;
        private Controllers.FirePhase lastFirePhase;
        private ObjectShowcase showcase;

        // Gameplay tracking
        private bool devMode;
        private bool selfieNeedsSpace;
        private double doorCooldownMs;

        private readonly HashSet<(int From, int To)> unlockedDoors = new();

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.Title = MenuTitle;
        }

        // The outermost player (possibly wrapped in decorators).
        // Replacing it rebinds the controls to the new wrapper.
        public IPlayer Player
        {
            get => player;
            set
            {
                player = value;
                RefreshGameplayController();
            }
        }

        public GameState State => gameState;

        public Room ActiveRoom => roomManager.ActiveRoom;

        public void RecallBoomerang()
        {
            foreach (IProjectile projectile in ActiveRoom.Projectiles.Projectiles)
            {
                if (projectile is BoomerangProjectile boomerang)
                {
                    boomerang.Recall();
                }
            }
        }

        public void ToggleHelp() => controlsOverlay.ToggleHelp();

        public void ToggleMute() => audio.ToggleMute();

        public void ActivateCamp()
        {
            if (State != GameState.Gameplay) return;
            if (checkpoints.Interact(Player))
            {
                audio.Play(checkpoints.Camp.Phase == CampPhase.Lighting ? GameSound.CampIgnite : GameSound.CampSaved);
            }
        }

        public void ActivateEnergon()
        {
            if (State != GameState.Gameplay || shotgun.Active || weaponUnlockPopup.IsOpen) return;
            if (!autopilot.TryStart(Player, weapons.SelectedKind, ActiveRoom, camera.ViewBounds)) return;

            weapons.CancelFire();
            lastFirePhase = FirePhase.Up;
            autopilotSystemController = ControllerFactory.CreateAutopilotController(this);
            audio.Play(GameSound.Item);
        }

        public void ReturnToCamp()
        {
            if (State != GameState.GameOver || !checkpoints.ActiveRoom.HasValue) return;
            respawnState.Open();
            SetState(GameState.Respawning, respawnState);
        }

        private void RestoreCheckpoint()
        {
            IPlayer root = Player;
            while (root is PlayerDecorator decorator) root = decorator.Inner;
            player = root;
            ((Player)root).RestoreAtCamp();
            shotgun.Reset();
            barrelStorm.Reset();
            weapons.CancelFire();
            lastFirePhase = Controllers.FirePhase.Up;
            roomManager.RespawnAt(checkpoints.ActiveRoom.Value, checkpoints.Respawn);
            checkpoints.EnterRoom(ActiveRoom.Level, roomManager.ActiveRoomIndex);
            collisionManager.SetWorldBounds(ActiveRoom.Level.WorldBounds);
            collisionManager.BuildTree(ActiveRoom.GetCollisionObjects(root));
            pendingDoor = null;
            doorCooldownMs = DoorCooldownDurationMs;
            camera.SnapTo(PlayerBounds(), ActiveRoom.Level.WorldBounds);
            Player = new RespawnProtection(root, this);
        }

        public void OpenSelfie()
        {
            if (gameState != GameState.Gameplay || autopilot.Active) return;

            selfieNeedsSpace = !selfieState.Open(
                ActiveRoom,
                Player,
                camera.GetViewMatrix());

            if (selfieNeedsSpace) return;

            SetState(GameState.Selfie, selfieState);
        }

        public void CloseSelfie()
        {
            SetState(GameState.Gameplay, gameplayState);
            RefreshGameplayController();
        }

        public void OpenGallery()
        {
            if (autopilot.Active || gameState is not (GameState.Gameplay or GameState.Victory)) return;

            galleryFromVictory = gameState == GameState.Victory;
            galleryState.Open();
            SetState(GameState.Gallery, galleryState);
        }

        public void CloseGallery()
        {
            if (galleryFromVictory)
            {
                SetState(GameState.Victory, victoryState);
                victoryState.Resume();
                return;
            }
            SetState(GameState.Gameplay, gameplayState);
            RefreshGameplayController();
        }

        public void OpenMap()
        {
            if (gameState == GameState.Gameplay && !autopilot.Active)
            {
                mapState.Open(roomManager.ActiveRoomIndex);
                SetState(GameState.RoomMap, mapState);
            }
        }

        public void CloseMap()
        {
            SetState(GameState.Gameplay, gameplayState);
            RefreshGameplayController();
        }

        // The mouse position in world space: window pixels -> virtual 960x540 -> plus camera offset.
        private Vector2 AimWorldPosition()
        {
            Point virtualMouse = Core.ScreenScale.ToVirtual(Mouse.GetState().Position);
            Rectangle view = camera.ViewBounds;
            return new Vector2(virtualMouse.X + view.Left, virtualMouse.Y + view.Top);
        }

        // Routes the left mouse button's fire phase to the equipped weapon each frame.
        public void HandleFire(Controllers.FirePhase phase)
        {
            if (gameState == GameState.Gameplay && !autopilot.Active)
            {
                lastFirePhase = phase;
                weapons.SetFirePhase(phase);
            }
        }

        // Equips weapon slot 0-3 when its weapon is unlocked.
        public void SelectWeapon(int index)
        {
            if (gameState == GameState.Gameplay && !autopilot.Active)
            {
                weapons.Select(index, Player);
            }
        }

        public void CallShotgun()
        {
            if (gameState == GameState.Gameplay)
            {
                shotgun.Call(
                    Player,
                    camera.ViewBounds,
                    ActiveRoom.Level.Blocks);
            }
        }

        public void FireShotgun()
        {
            if (gameState == GameState.Gameplay)
            {
                shotgun.Fire(Player);
            }
        }

        public void StartGame()
        {
            SetState(GameState.Gameplay, gameplayState);
            audio.StartMusic();
            Window.Title = GameplayTitle;
        }

        private void StartSelectedOutfit()
        {
            PlayerSpriteFactory.Instance.SelectOutfit(outfits.Selected.Texture);
            if (Player is Player playerStartingRun) playerStartingRun.RefreshAppearance();
            StartGame();
        }

        public void ResetGame()
        {
            audio.StopMusic();
            barrelStorm?.Reset();
            InitializeGameObjects();
            SetState(GameState.StartMenu, menuState);
            menuState.Open();
            audio.StartTitleMusic();
            Window.Title = MenuTitle;
        }

        public void NextRoom() => SwitchRoom(roomManager.SwitchNext);

        public void PreviousRoom() => SwitchRoom(roomManager.SwitchPrevious);

        public void GoToRoom(int roomIndex) =>
            SwitchRoom(() => roomManager.SwitchTo(roomIndex));

        public void DamagePlayer()
        {
            if (Player is DamagedPlayer || !Player.TakeDamage())
            {
                return;
            }

            Player = new DamagedPlayer(Player, this);
            audio.Play(GameSound.Hurt);
        }

        public void RemovePlayerDecorator(PlayerDecorator decorator)
        {
            Player = PlayerDecorator.RemoveFromChain(Player, decorator);
        }

        protected override void Initialize()
        {
            graphics.PreferredBackBufferWidth = WindowWidth;
            graphics.PreferredBackBufferHeight = WindowHeight;
            graphics.ApplyChanges();

            Core.ScreenScale.Configure(ScreenWidth, ScreenHeight, WindowWidth, WindowHeight);

            gameState = GameState.StartMenu;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            sceneTarget = new RenderTarget2D(GraphicsDevice, ScreenWidth, ScreenHeight);

            titleTexture = Content.Load<Texture2D>("Sprites/backgrounds/dilloStartTest");

            gameplayFilmGrain = new FilmGrainRenderer(GraphicsDevice)
            {
                Intensity = 0.02f
            };

            // Load the repeating background.
            backgroundTexture = Content.Load<Texture2D>("Sprites/Brown");
            backgroundRenderer = new BackgroundRenderer(backgroundTexture);
            cloudRenderer = new CloudRenderer(GraphicsDevice);


            shotgun = new ShotgunAbility(
                Content.Load<Texture2D>("Sprites/Shotgun-helper"),
                Content.Load<Texture2D>("Sprites/Shotgun-weapon"));

            audio.Load(Content);

            SpriteAtlas.LoadAllTextures(Content);
            PlayerSpriteFactory.Instance.LoadAllTextures(Content);
            outfits = new OutfitSelection(
                new OutfitSelection.Option("Default", PlayerSpriteFactory.Instance.OutfitTexture),
                new OutfitSelection.Option("Blue", Content.Load<Texture2D>("Sprites/dilloCostumes/dilloBlue")),
                new OutfitSelection.Option("Black & White", Content.Load<Texture2D>("Sprites/dilloCostumes/dilloBW")));
            EnemySpriteFactory.Instance.LoadAllTextures(Content);
            ProjectileSpriteFactory.Instance.LoadAllTextures(Content);

            weapons.LoadPreviews();

            BlockSpriteFactory.Instance.LoadAllTextures(Content);
            ItemSpriteFactory.Instance.LoadAllTextures(Content);

            SpriteFont uiFont = Content.Load<SpriteFont>("Fonts/Controls");
            mazeFogRenderer = new MazeFogRenderer(GraphicsDevice, uiFont);
            SpriteFont uiFontLarge = Content.Load<SpriteFont>("Fonts/Controls-Large");

            controlsOverlay = new ControlsOverlay(uiFontLarge, GraphicsDevice);
            weaponUnlockPopup = new WeaponUnlockPopup(GraphicsDevice, uiFontLarge);
            campRenderer = new CampRenderer(Content.Load<Texture2D>("Sprites/armadillo-campfire"));
            respawnState = new RespawnState(GraphicsDevice, DrawActiveGameplay,
                RestoreCheckpoint, () => { StartGame(); RefreshGameplayController(); });
            Texture2D wantedPoster = Content.Load<Texture2D>("Sprites/eagle-wanted-poster");
            bossIntroState = new BossIntroState(
                wantedPoster,
                uiFont, BlockSpriteFactory.Instance.CreateDoorSprite(-1, true), ArenaSpriteAtlas.Barrel(),
                DrawBossIntroWorld, audio.Play, CloseBossIntro, ToggleMute);
            victoryState = new VictoryState(GraphicsDevice, wantedPoster, uiFontLarge,
                new Point(ScreenWidth, ScreenHeight), DrawVictoryWorld, ResetGame, Exit, ToggleMute,
                OpenGallery, () => audio.Play(GameSound.Victory), audio.PlayShutter);

            shadowRenderer = new ShadowRenderer(
            GraphicsDevice,
            spriteBatch,
            ScreenWidth,
            ScreenHeight);
            shadowRenderer.Opacity = 0.02f;
            shadowRenderer.Spread = 10;
            shadowRenderer.Offset = new Vector2(0f, 5f);

            menuState = new MenuState(
                controlsOverlay,
                GraphicsDevice,
                StartSelectedOutfit,
                ResetGame,
                ToggleMute,
                Exit,
                () => State,
                () => Player,
                MenuColor,
                ReturnToCamp,
                () => checkpoints.ActiveRoom.HasValue,
                outfitMenu: new OutfitMenu(uiFontLarge, outfits, controlsOverlay, StartSelectedOutfit));

            titleScreenState = new TitleScreenState(
                titleTexture,
                GraphicsDevice,
                uiFontLarge,
                () =>
                {
                    SetState(GameState.StartMenu, menuState);
                    menuState.Open();
                });

            selfieSprites = new SelfieSpriteFactory(Content);
            selfieState = new SelfieState(
                new SelfieScreen(
                    GraphicsDevice,
                    selfieSprites,
                    controlsOverlay,
                    ScreenWidth,
                    ScreenHeight,
                    DrawGameplayWorld),
                CloseSelfie,
                ToggleMute,
                Exit,
                audio.PlayShutter);

            galleryState = new GalleryState(
                GraphicsDevice,
                uiFont,
                CloseGallery,
                ToggleMute,
                MenuColor);

            playerHud = new PlayerHud(Content.Load<SpriteFont>("Fonts/Hud"));
            aimPreview = new AimPreview(GraphicsDevice);

            mapState = new MapState(
                GraphicsDevice,
                uiFont,
                weapons,
                roomFactory,
                CloseMap,
                ToggleMute,
                () => roomManager,
                () => Player,
                MenuColor,
                GameplayColor);


            gameplayState = new GameplayState(
                gameTime => gameplayFilmGrain.Update(gameTime),
                () => shotgun.SetAim(Keyboard.GetState()),
                () => shotgun.Active,
                gameTime => shotgun.Update(gameTime),
                () => selfieShortcut.Update(),
                () => State == GameState.Gameplay,
                UpdateGameplayFrame,
                spriteBatch,
                () => roomManager.ActiveRoom,
                room => DrawGameplayWorld(room),
                batch => barrelStorm.DrawOverlay(batch),
                DrawHud);


            showcase = new ObjectShowcase();

            barrelStorm?.Dispose();

            barrelStorm = new BarrelStorm(
                GraphicsDevice,
                audio.Play,
                Content.Load<Texture2D>("Sprites/additionalItemSprites"));

            InitializeGameObjects();

            SetState(GameState.StartMenu, titleScreenState);
            audio.StartTitleMusic();
        }

        protected override void Update(GameTime gameTime)
        {
            audio.UpdateUnlockMusic(gameTime);
            cloudRenderer?.Update(gameTime);
            mazeFogRenderer?.Update(gameTime);
            if (State == GameState.Gameplay && weaponUnlockPopup?.IsOpen == true)
            {
                MouseState mouse = Mouse.GetState();
                var position = new Point(mouse.X * ScreenWidth / WindowWidth, mouse.Y * ScreenHeight / WindowHeight);
                weaponUnlockPopup.Update(gameTime, new Rectangle(0, 0, ScreenWidth, ScreenHeight), position);
                if (!weaponUnlockPopup.IsOpen)
                {
                    RefreshGameplayController();
                }
                base.Update(gameTime);
                return;
            }
            currentState.Update(gameTime);
            UpdateCampAudio();
            base.Update(gameTime);
        }

        private void UpdateCampAudio()
        {
            const float hearingDistance = 220f;
            const float maximumVolume = 0.30f;
            float volume = 0f;
            if (State == GameState.Gameplay && checkpoints.Camp is { Phase: CampPhase.Lit } camp)
            {
                Vector2 fire = camp.Position + new Vector2(24, 48);
                float distance = Vector2.Distance(Player.Center, fire);
                volume = maximumVolume * MathHelper.Clamp(1f - distance / hearingDistance, 0f, 1f);
            }
            audio.SetCampCrackleVolume(volume);
        }

        private void CaptureGameplayShadows(Room room, Matrix view, Action<SpriteBatch> drawEnemies, Action<SpriteBatch> drawActors)
        {
            shadowRenderer.Capture(spriteBatch =>
            {
                // Blocks
                foreach (IBlock block in room.Level.Blocks)
                {
                    block.Draw(spriteBatch);
                }

                // Items
                foreach (IItem item in room.Level.Items)
                {
                    item.Draw(spriteBatch);
                }

                drawEnemies(spriteBatch);
                drawActors(spriteBatch);
            }, view);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                roomManager?.Unload();

                // States
                selfieState?.Dispose();
                galleryState?.Dispose();
                titleScreenState?.Dispose();
                respawnState?.Dispose();
                victoryState?.Dispose();

                // Rendering
                shadowRenderer?.Dispose();
                gameplayFilmGrain?.Dispose();
                cloudRenderer?.Dispose();
                mazeFogRenderer?.Dispose();
                weaponUnlockPopup?.Dispose();

                // Gameplay systems
                barrelStorm?.Dispose();
                audio.Dispose();
                controlsOverlay?.Dispose();
                aimPreview?.Dispose();

                // Graphics resources
                sceneTarget?.Dispose();
                spriteBatch?.Dispose();
            }

            base.Dispose(disposing);
        }

        protected override void Draw(GameTime gameTime)
{
    // Title and menu screens render directly at window resolution.
    if (State == GameState.StartMenu || State == GameState.GameOver)
    {
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);

        currentState.Draw(spriteBatch);

        base.Draw(gameTime);
        return;
    }

    // Gameplay and other screens retain virtual-resolution rendering.
    GraphicsDevice.SetRenderTarget(sceneTarget);
    currentState.Draw(spriteBatch);

    GraphicsDevice.SetRenderTarget(null);
    GraphicsDevice.Clear(Color.Black);

    spriteBatch.Begin(samplerState: SamplerState.PointClamp);
    spriteBatch.Draw(
        sceneTarget,
        new Rectangle(0, 0, WindowWidth, WindowHeight),
        Color.White);
    spriteBatch.End();

    base.Draw(gameTime);
}

        private void SetState(GameState state, IGameState screen)
        {
            gameState = state;
            currentState = screen;
        }

        private void DrawActiveGameplay()
        {
            gameplayState.Draw(spriteBatch);
        }

        private void DrawGameplayWorld(Room room, Action<SpriteBatch> drawEnemies = null,
            Action<SpriteBatch> drawActors = null) =>
            DrawWorldFromCamera(room, camera, drawEnemies, drawActors);

        private void DrawWorldFromCamera(Room room, Camera2D viewCamera, Action<SpriteBatch> drawEnemies,
            Action<SpriteBatch> drawActors, bool showArenaHud = true)
        {
            Matrix view = viewCamera.GetViewMatrix();
            Rectangle viewBounds = viewCamera.ViewBounds;
            CaptureGameplayShadows(room, view, drawEnemies ?? room.DrawEnemies, drawActors ?? Player.Draw);
            GraphicsDevice.Clear(GameplayColor);

            // Background
            spriteBatch.Begin(
                samplerState: SamplerState.PointClamp,
                transformMatrix: view);

            backgroundRenderer.Draw(
                spriteBatch,
                viewBounds,
                roomManager.ActiveRoomIndex);

            spriteBatch.End();
            cloudRenderer.Draw(
                spriteBatch,
                viewBounds,
                view,
                roomManager.ActiveRoomIndex);

            // Shadows
            shadowRenderer.Draw();

            // World objects
            spriteBatch.Begin(
                samplerState: SamplerState.PointClamp,
                transformMatrix: view);

            room.Draw(spriteBatch, drawEnemies, showArenaHud);
            campRenderer.Draw(spriteBatch, checkpoints.Camp, checkpoints.IsActive);
            barrelStorm.DrawParticles(spriteBatch);
            if (drawActors == null)
            {
                DrawAimPreview();
                Player.Draw(spriteBatch);
                shotgun.Draw(spriteBatch, Player);
            }
            else drawActors(spriteBatch);

            spriteBatch.End();

            mazeFogRenderer.Draw(spriteBatch, room, Player, viewBounds, view);

            // Screen effects
            gameplayFilmGrain.Draw(
                spriteBatch,
                new Rectangle(0, 0, ScreenWidth, ScreenHeight));
        }

        private void DrawBossIntroWorld(float focus, float shake, Action<SpriteBatch> drawProps)
        {
            Point target = (Vector2.Lerp(PlayerBounds().Center.ToVector2(), bossIntroFocus.ToVector2(), focus)
                + new Vector2(0, shake)).ToPoint();
            bossIntroCamera.SnapTo(new Rectangle(target.X, target.Y, 0, 0), ActiveRoom.Level.WorldBounds);
            DrawWorldFromCamera(ActiveRoom, bossIntroCamera, DrawEnemiesWithoutBossHealth, Player.Draw, showArenaHud: false);
            spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: bossIntroCamera.GetViewMatrix());
            drawProps(spriteBatch);
            spriteBatch.End();
        }

        private void DrawEnemiesWithoutBossHealth(SpriteBatch batch) => ActiveRoom.DrawEnemies(batch, showBossHealth: false);

        private void DrawVictoryWorld() =>
            DrawWorldFromCamera(ActiveRoom, camera, DrawEnemiesWithoutBossHealth, DrawVictoryPose, showArenaHud: false);

        private void DrawVictoryPose(SpriteBatch batch)
        {
            Rectangle player = PlayerBounds();
            victoryPose.Draw(batch, new Point(player.Center.X, player.Bottom));
        }

        private void CloseBossIntro()
        {
            SetState(GameState.Gameplay, gameplayState);
            audio.ResumeMusic();
            RefreshGameplayController();
        }
        private void DrawAimPreview()
        {
            bool active = lastFirePhase == Controllers.FirePhase.Pressed
                || lastFirePhase == Controllers.FirePhase.Held || autopilot.Active;
            float molotovCharge = autopilot.Active ? 1f : weapons.MolotovCharge;
            aimPreview.Draw(spriteBatch, Player, weapons.SelectedKind, molotovCharge, active, IsAimPointBlocked);
        }

        // True when a world point sits inside a solid block or a live enemy; the aim guide stops there.
        private bool IsAimPointBlocked(Point worldPoint)
        {
            Room room = roomManager.ActiveRoom;
            foreach (IBlock block in room.Level.Blocks)
            {
                if (block.IsSolid && block.Bounds.Contains(worldPoint))
                {
                    return true;
                }
            }
            foreach (IGameObject gameObject in room.Enemies.Objects)
            {
                if (gameObject is IEnemy { IsDestroyed: false } enemy && enemy.Bounds.Contains(worldPoint))
                {
                    return true;
                }
            }
            return false;
        }

        private void DrawHud(Room room)
        {
            playerHud.Draw(spriteBatch, Player, weapons);
            foreach (IProjectile projectile in room.Projectiles.Projectiles)
            {
                if (projectile is BoomerangProjectile { IsActive: true, IsStuck: true })
                {
                    controlsOverlay.DrawSmallText(spriteBatch, "X: Recall boomerang", 350, 110, true);
                }
            }
            if (checkpoints.Camp?.CanInteract(Player) == true)
            {
                string prompt = checkpoints.IsActive ? "Checkpoint set" : "F: Light / activate camp";
                controlsOverlay.DrawSmallText(spriteBatch, prompt, 26, 119, true);
            }

            playerHud.DrawEquipmentHints(spriteBatch, selfieNeedsSpace, audio.IsMuted, autopilot.Status, autopilot.Active);

            if (roomManager.ActiveRoomIndex == 0 &&
                room.Level.HasIntactReinforcedCrate)
            {
                controlsOverlay.DrawSmallText(
                    spriteBatch,
                    "SHIFT to transform. Roll into the blue crate.",
                    26, 98, false);
            }

            showcase.Draw(spriteBatch, controlsOverlay);

            controlsOverlay.DrawGameplayHelp(
                spriteBatch,
                Player,
                room.Objective);

            if (devMode)
            {
                controlsOverlay.DrawDevControls(
                    spriteBatch,
                    GraphicsDevice.Viewport);
            }
            weaponUnlockPopup.Draw(spriteBatch, new Rectangle(0, 0, ScreenWidth, ScreenHeight));
        }

        private void InitializeGameObjects()
        {
            checkpoints.Reset();
            autopilot.Reset();
            bossIntroSeen = false;
            weaponUnlockPopup?.Reset();
            shotgun.Reset();
            selfieNeedsSpace = false;

            roomManager?.Unload();
            roomManager = null;

            roomFactory.StartNewGame();

            Level initialLevel = roomFactory.LoadLevel(0);

            IProjectileManager initialProjectiles = new ProjectileManager();

            collisionManager = new CollisionManager(
                ScreenWidth,
                ScreenHeight,
                DamagePlayer,
                door => pendingDoor = door);

            player = new Player(
                initialLevel.PlayerStart,
                initialLevel.Blocks,
                initialProjectiles,
                initialLevel.Gravity,
                collisionManager);

            ((Player)player).SoundRequested += audio.Play;

            // Default to the boomerang now that the player (weapon loadout) exists.
            weapons.Select(0, player);

            Room initialRoom = RoomFactory.CreateRoom(
                initialLevel,
                player,
                initialProjectiles,
                collisionManager);

            roomManager = new RoomManager(
                initialRoom,
                roomFactory.RoomCount,
                player,
                index => RoomFactory.CreateRoom(
                    roomFactory.LoadLevel(index),
                    Player,
                    new ProjectileManager(),
                    collisionManager));

            camera = new Camera2D(ScreenWidth, ScreenHeight);

            camera.SnapTo(
                PlayerBounds(),
                roomManager.ActiveRoom.Level.WorldBounds);

            collisionManager.SetWorldBounds(
                roomManager.ActiveRoom.Level.WorldBounds);

            pendingDoor = null;
            doorCooldownMs = 0;
            lockedDoorSoundCooldown.Reset();
            doorReentryGuard.Reset();
            unlockedDoors.Clear();
            checkpoints.EnterRoom(initialLevel, 0);

            RefreshGameplayController();
        }

        private void UpdateGameplayFrame(GameTime gameTime)
        {
            if (autopilot.Active)
            {
                autopilotSystemController.Update();
            }
            else
            {
                gameplayController.Update();
                if (devMode && !autopilot.Active) devController.Update();
            }

            if (State == GameState.Gameplay && !shotgun.Active)
            {
                UpdateGameplay(gameTime);
            }
        }

        public void ToggleDevMode()
        {
            devMode = !devMode;
            // Entering dev mode grants every weapon so they can be tested without finding pickups.
            if (devMode)
            {
                Player.UnlockAllWeapons();
            }
        }

        public bool IsDevMode => devMode;

     

        private void UpdateGameplay(GameTime gameTime)
        {
            Room activeRoom = roomManager.ActiveRoom;

            bool hadAutopilot = autopilot.Active;
            autopilot.Update(Player, activeRoom, camera.ViewBounds, gameTime);
            if (hadAutopilot)
            {
                if (!autopilot.Active) RefreshGameplayController();
            }
            else
            {
                Player.SetAimTarget(AimWorldPosition());
                weapons.Update(Player, gameTime);
            }

            activeRoom.Update(gameTime);
            if (checkpoints.Update(gameTime)) audio.Play(GameSound.CampSaved);

            barrelStorm.Update(gameTime, camera.ViewBounds);

            Player.Update(gameTime);

            KeepPlayerInRoom();

            camera.Follow(
                PlayerBounds(),
                activeRoom.Level.WorldBounds,
                gameTime);

            ApplyPowerUps(activeRoom.CollectItems(Player));
            if (weaponUnlockPopup.IsOpen)
            {
                weapons.CancelFire();
                return;
            }

            showcase.Update(gameTime);

            collisionManager.BuildTree(
                activeRoom.GetCollisionObjects(Player));

            collisionManager.DetectCollision();

            Door touchedDoor = pendingDoor;
            pendingDoor = null;
            if (doorReentryGuard.ShouldSuppress(touchedDoor, PlayerBounds()))
            {
                touchedDoor = null;
            }

            lockedDoorSoundCooldown.Update(gameTime.ElapsedGameTime);
            if (doorCooldownMs > 0)
            {
                doorCooldownMs -= gameTime.ElapsedGameTime.TotalMilliseconds;
            }
            else if (touchedDoor != null && Player.Health > 0)
            {
                UseDoor(touchedDoor);
            }

            CheckForGameEnd();
        }

        private void ApplyPowerUps(IReadOnlyList<IItem> collected)
        {
            bool keyCollected = false;
            bool otherCollected = false;
            foreach (IItem item in collected)
            {
                if (item is ResourcePickup { Kind: ItemKind.Key }) keyCollected = true;
                else otherCollected = true;
                if (item is WeaponPickup { IsNewUnlock: true } pickup)
                {
                    weaponUnlockPopup.Show(pickup.Weapon);
                    audio.PlayWeaponUnlock(pickup.Weapon);
                }
                if (item is IPowerUp powerUp)
                {
                    Player = powerUp.Apply(Player, this);
                }
            }
            if (keyCollected) audio.Play(GameSound.KeyPickup);
            if (otherCollected && !weaponUnlockPopup.IsOpen)
            {
                audio.Play(GameSound.Pickup);
            }
        }

        private void CheckForGameEnd()
        {
            if (Player.Health <= 0)
            {
                EndGame(
                    GameState.GameOver,
                    checkpoints.ActiveRoom.HasValue
                        ? "Game Over - Returning to camp"
                        : "Game Over - R to reset, Q to quit");
            }
            else if (roomManager.ActiveRoom.IsGoalReached)
            {
                EndGame(
                    GameState.Victory,
                    "Bounty Claimed - P for victory photo, R to play again");
            }
        }

        private void EndGame(GameState endState, string title)
        {
            autopilot.Reset();
            barrelStorm.CancelRoomEffect();

            audio.StopMusic();

            Window.Title = title;
            if (endState == GameState.Victory)
            {
                Rectangle playerBounds = PlayerBounds();
                camera.SnapTo(playerBounds, ActiveRoom.Level.WorldBounds);
                victoryPose = selfieSprites.CreatePlayer(Player.IsInBallForm, Player.Facing == Direction.Left);
                victoryState.Open(Player.Inventory.EnergonCollected, playerBounds.Center.X - camera.ViewBounds.Left);
                SetState(GameState.Victory, victoryState);
                return;
            }

            audio.Play(GameSound.Defeat);
            SetState(endState, menuState);
            menuState.Open();
        }

        // Resolves a door the player touched:
        // relative (legacy) or targeted, honoring locks and keys.
        private void UseDoor(Door door)
        {
            if (!door.Spec.IsTargeted)
            {
                // Legacy '<' / '>' door: move relative to the current room.
                if (door.Direction > 0)
                {
                    NextRoom();
                }
                else if (door.Direction < 0)
                {
                    PreviousRoom();
                }

                return;
            }

            int target = door.TargetRoomIndex.Value;

            if (target < 0 || target >= roomManager.RoomCount)
            {
                return;
            }

            (int From, int To) id =
                (roomManager.ActiveRoomIndex, target);

            if (door.LockedBehind && !unlockedDoors.Contains(id))
            {
                // The door was locked behind the player on entry. Passing back through requires
                // holding a key but does not spend one.
                if (Player.KeyCount <= 0)
                {
                    PlayLockedDoorSound();
                    return;
                }

                door.LockedBehind = false;
                door.IsLocked = false;
                unlockedDoors.Add(id);
                // Persist so the door stays open (not relocked) on later entries to this level.
                roomManager.ActiveRoom.Level.UnlockDoorTo(target);
                audio.Play(GameSound.DoorUnlock);
            }
            else if (door.IsLocked && !unlockedDoors.Contains(id))
            {
                if (!Player.TryUseKey())
                {
                    // No key: leave the door shut.
                    PlayLockedDoorSound();
                    return;
                }

                unlockedDoors.Add(id);
                door.IsLocked = false;
                // Persist so this door stays open when its room is rebuilt (e.g. back in the hub).
                roomManager.ActiveRoom.Level.UnlockDoorTo(target);
                audio.Play(GameSound.DoorUnlock);
            }

            GoToRoom(target);
        }

        private void PlayLockedDoorSound()
        {
            if (!lockedDoorSoundCooldown.TryStart()) return;
            audio.Play(GameSound.DoorLocked);
        }

        private void SwitchRoom(System.Action switchRoom)
        {
            int previousRoomIndex = roomManager.ActiveRoomIndex;
            shotgun.ClearSpaceWarning();

            barrelStorm.CancelRoomEffect();

            selfieNeedsSpace = false;

            switchRoom();
            checkpoints.EnterRoom(ActiveRoom.Level, roomManager.ActiveRoomIndex);

            if (roomManager.ActiveRoomIndex != previousRoomIndex)
            {
                autopilot.Reset();
                doorReentryGuard.Arm(FindArrivalDoor(previousRoomIndex), PlayerBounds());
            }

            // Arm the door cooldown so the player does not re-trigger a door on arrival.
            doorCooldownMs = DoorCooldownDurationMs;
            pendingDoor = null;

            collisionManager.SetWorldBounds(
                roomManager.ActiveRoom.Level.WorldBounds);

            collisionManager.BuildTree(
                roomManager.ActiveRoom.GetCollisionObjects(Player));

            camera.SnapTo(
                PlayerBounds(),
                roomManager.ActiveRoom.Level.WorldBounds);

            RefreshGameplayController();
            if (roomManager.ActiveRoomIndex != previousRoomIndex)
            {
                TryOpenBossIntro(previousRoomIndex);
            }
        }

        private void TryOpenBossIntro(int previousRoomIndex)
        {
            if (bossIntroSeen || State != GameState.Gameplay || Player.Health <= 0 ||
                ActiveRoom.Level.Name != ArenaLayout.RoomName) return;

            foreach (IGameObject enemy in ActiveRoom.Enemies.Objects)
            {
                if (enemy is not Boss { IsDefeated: false } boss) continue;

                bossIntroSeen = true;
                bossIntroFocus = boss.Center.ToPoint();
                bossIntroState.Open(FindArrivalDoor(previousRoomIndex)?.Bounds, bossIntroFocus,
                    ActiveRoom.Level.Blocks, ActiveRoom.Level.WorldBounds.Bottom);
                audio.PauseMusic();
                SetState(GameState.BossIntro, bossIntroState);
                return;
            }
        }

        private Door FindArrivalDoor(int fromRoomIndex)
        {
            foreach (IGameObject gameObject in roomManager.ActiveRoom.GetCollisionObjects(Player))
            {
                if (gameObject is Door door && door.TargetRoomIndex == fromRoomIndex)
                {
                    return door;
                }
            }
            return null;
        }

        public void ActivateBarrelStorm()
        {
            if (gameState == GameState.Gameplay &&
                roomManager?.ActiveRoom != null)
            {
                barrelStorm.TryActivate(
                    roomManager.ActiveRoom.Projectiles,
                    camera.ViewBounds,
                    roomManager.ActiveRoom.Level.WorldBounds);
            }
        }

        private void RefreshGameplayController()
        {
            if (roomManager?.ActiveRoom == null)
            {
                return;
            }

            gameplayController = ControllerFactory.CreateGameplayController(
                this,
                Player,
                showcase.Blocks,
                showcase.Items,
                showcase.Enemies);

            devController = ControllerFactory.CreateDevController(
                this,
                showcase.Blocks,
                showcase.Items,
                showcase.Enemies);

            selfieShortcut = ControllerFactory.CreateSelfieShortcut(this);
        }

        private void KeepPlayerInRoom()
        {
            Rectangle bounds =
                roomManager.ActiveRoom.Level.WorldBounds;

            Vector2 minimum = new Vector2(
                bounds.Left,
                bounds.Top);

            Vector2 maximum = new Vector2(
                bounds.Right - Player.Width,
                bounds.Bottom - Player.Height);

            Player.Position = Vector2.Clamp(
                Player.Position,
                minimum,
                maximum);
        }

        private Rectangle PlayerBounds() =>
            new Rectangle(
                (int)Player.Position.X,
                (int)Player.Position.Y,
                Player.Width,
                Player.Height);
    }
}
