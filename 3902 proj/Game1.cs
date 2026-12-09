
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
        private ScreenRenderer screenRenderer;

        private Texture2D titleTexture;

        private RoomSceneRenderer roomSceneRenderer;
        private WeaponUnlockPopup weaponUnlockPopup;
        private OutfitSelection outfits;

        // Game states
        private GameState gameState;
        private IGameState currentState;

        private TitleScreenState titleScreenState;
        private MenuState menuState;
        private GameplayState gameplayState;
        private MapState mapState;
        private SelfieState selfieState;
        private GalleryState galleryState;
        private VictoryState victoryState;
        private bool galleryFromVictory;
        private SelfieSpriteFactory selfieSprites;
        private RespawnState respawnState;
        private BossIntroState bossIntroState;
        private bool bossIntroSeen;
        private CampRenderer campRenderer;
        private readonly CheckpointManager checkpoints = new();
        private readonly EnergonAutopilot autopilot = new();
        private IController autopilotSystemController;

        // Gameplay systems
        private readonly RoomFactory roomFactory = RoomFactory.CreateCampaign();

        private CollisionManager collisionManager;
        private RoomManager roomManager;
        private Camera2D camera;
        private readonly DoorInteraction doorInteraction;

        private Player basePlayer;
        private IPlayer player;

        private readonly WeaponSelection weapons = new();
        private ShotgunAbility shotgun;
        private BarrelStorm barrelStorm;
        private readonly GameAudio audio = new();

        // Controllers
        private IController gameplayController;
        private IController devController;
        private IController selfieShortcut;

        // UI
        private ControlsOverlay controlsOverlay;
        private GameplayHud gameplayHud;
        private AimPreview aimPreview;
        private Controllers.FirePhase lastFirePhase;
        private ObjectShowcase showcase;

        // Gameplay tracking
        private bool devMode;
        private bool selfieNeedsSpace;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            doorInteraction = new DoorInteraction(audio.Play);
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
            player = basePlayer;
            basePlayer.RestoreAtCamp();
            shotgun.Reset();
            barrelStorm.Reset();
            weapons.CancelFire();
            lastFirePhase = Controllers.FirePhase.Up;
            roomManager.RespawnAt(checkpoints.ActiveRoom.Value, checkpoints.Respawn);
            checkpoints.EnterRoom(ActiveRoom.Level, roomManager.ActiveRoomIndex);
            RefreshRoomCollision();
            doorInteraction.StartArrivalCooldown();
            camera.SnapTo(PlayerBounds(), ActiveRoom.Level.WorldBounds);
            Player = new RespawnProtection(basePlayer, this);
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
            basePlayer.RefreshAppearance();
            SetState(GameState.Gameplay, gameplayState);
            audio.StartMusic();
            Window.Title = GameplayTitle;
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

            screenRenderer = new ScreenRenderer(spriteBatch, new Point(ScreenWidth, ScreenHeight),
                new Point(WindowWidth, WindowHeight));

            titleTexture = Content.Load<Texture2D>("Sprites/backgrounds/dilloStartTest");

            shotgun = new ShotgunAbility(
                Content.Load<Texture2D>("Sprites/Shotgun-helper"),
                Content.Load<Texture2D>("Sprites/Shotgun-weapon"));

            audio.Load(Content);

            SpriteAtlas.LoadAllTextures(Content);
            outfits = new OutfitSelection(Content);
            PlayerSpriteFactory.Instance.LoadAllTextures(Content, outfits);
            EnemySpriteFactory.Instance.LoadAllTextures(Content);
            ProjectileSpriteFactory.Instance.LoadAllTextures(Content);

            weapons.LoadPreviews();

            BlockSpriteFactory.Instance.LoadAllTextures(Content);
            ItemSpriteFactory.Instance.LoadAllTextures(Content);

            SpriteFont uiFont = Content.Load<SpriteFont>("Fonts/Controls");
            SpriteFont uiFontLarge = Content.Load<SpriteFont>("Fonts/Controls-Large");
            roomSceneRenderer = new RoomSceneRenderer(spriteBatch, new Point(ScreenWidth, ScreenHeight),
                Content.Load<Texture2D>("Sprites/Brown"), uiFont, GameplayColor);

            controlsOverlay = new ControlsOverlay(uiFontLarge, GraphicsDevice);
            weaponUnlockPopup = new WeaponUnlockPopup(GraphicsDevice, uiFontLarge, Content);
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

            menuState = new MenuState(
                controlsOverlay,
                GraphicsDevice,
                StartGame,
                ResetGame,
                ToggleMute,
                Exit,
                () => State,
                () => Player,
                MenuColor,
                ReturnToCamp,
                () => checkpoints.ActiveRoom.HasValue,
                outfitMenu: new OutfitMenu(uiFontLarge, outfits, controlsOverlay, StartGame));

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

            showcase = new ObjectShowcase();
            gameplayHud = new GameplayHud(new PlayerHud(Content.Load<SpriteFont>("Fonts/Hud")),
                controlsOverlay, showcase, weapons, checkpoints, autopilot);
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
                roomSceneRenderer.UpdateGameplayEffects,
                () => shotgun.SetAim(Keyboard.GetState()),
                () => shotgun.Active,
                gameTime => shotgun.Update(gameTime),
                () => selfieShortcut.Update(),
                () => State == GameState.Gameplay,
                UpdateGameplayFrame,
                () => roomManager.ActiveRoom,
                room => DrawGameplayWorld(room),
                batch => barrelStorm.DrawOverlay(batch),
                DrawHud);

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
            roomSceneRenderer?.Update(gameTime);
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
                roomSceneRenderer?.Dispose();
                weaponUnlockPopup?.Dispose();

                // Gameplay systems
                barrelStorm?.Dispose();
                audio.Dispose();
                controlsOverlay?.Dispose();
                aimPreview?.Dispose();

                // Graphics resources
                screenRenderer?.Dispose();
                spriteBatch?.Dispose();
            }

            base.Dispose(disposing);
        }

        protected override void Draw(GameTime gameTime)
        {
            bool useVirtualResolution = State is not (GameState.StartMenu or GameState.GameOver);
            screenRenderer.Draw(currentState, useVirtualResolution);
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
            roomSceneRenderer.Draw(room, roomManager.ActiveRoomIndex, Player, camera, DrawRoomProps,
                drawActors ?? DrawGameplayActors, drawActors ?? Player.Draw, drawEnemies);

        private void DrawRoomProps(SpriteBatch batch)
        {
            campRenderer.Draw(batch, checkpoints.Camp, checkpoints.IsActive);
            barrelStorm.DrawParticles(batch);
        }

        private void DrawGameplayActors(SpriteBatch batch)
        {
            bool aiming = lastFirePhase is FirePhase.Pressed or FirePhase.Held || autopilot.Active;
            float charge = autopilot.Active ? 1f : weapons.MolotovCharge;
            aimPreview.Draw(batch, ActiveRoom, Player, weapons.SelectedKind, charge, aiming);
            Player.Draw(batch);
            shotgun.Draw(batch, Player, weapons.SelectedKind);
        }

        private void DrawBossIntroWorld(Point eagleCenter, float focus, float shake, Action<SpriteBatch> drawProps)
        {
            Point target = (Vector2.Lerp(PlayerBounds().Center.ToVector2(), eagleCenter.ToVector2(), focus)
                + new Vector2(0, shake)).ToPoint();
            roomSceneRenderer.DrawBossIntro(ActiveRoom, roomManager.ActiveRoomIndex, Player, target, DrawRoomProps, drawProps);
        }

        private void DrawVictoryWorld(SelfiePose pose)
        {
            Rectangle player = PlayerBounds();
            Point feet = new Point(player.Center.X, player.Bottom);
            roomSceneRenderer.DrawCutscene(ActiveRoom, roomManager.ActiveRoomIndex, Player, camera, DrawRoomProps,
                batch => pose.Draw(batch, feet));
        }

        private void CloseBossIntro()
        {
            SetState(GameState.Gameplay, gameplayState);
            audio.ResumeMusic();
            RefreshGameplayController();
        }
        private void DrawHud(SpriteBatch batch, Room room)
        {
            gameplayHud.Draw(batch, room, Player, isStartingRoom: roomManager.ActiveRoomIndex == 0,
                selfieNeedsSpace: selfieNeedsSpace, isMuted: audio.IsMuted, devMode: devMode);
            weaponUnlockPopup.Draw(batch, new Rectangle(0, 0, ScreenWidth, ScreenHeight));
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
                doorInteraction.RecordContact);

            basePlayer = new Player(
                initialLevel.PlayerStart,
                initialLevel.Blocks,
                initialProjectiles,
                initialLevel.Gravity,
                collisionManager);

            basePlayer.SoundRequested += audio.Play;
            player = basePlayer;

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

            doorInteraction.Reset();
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

            if (doorInteraction.Update(gameTime.ElapsedGameTime, Player, PlayerBounds(), roomManager) is int destination)
            {
                GoToRoom(destination);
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
                victoryState.Open(Player, playerBounds.Center.X - camera.ViewBounds.Left);
                SetState(GameState.Victory, victoryState);
                return;
            }

            audio.Play(GameSound.Defeat);
            SetState(endState, menuState);
            menuState.Open();
        }

        private void SwitchRoom(System.Action switchRoom)
        {
            int previousRoomIndex = roomManager.ActiveRoomIndex;
            shotgun.ClearSpaceWarning();

            barrelStorm.CancelRoomEffect();

            selfieNeedsSpace = false;

            switchRoom();
            checkpoints.EnterRoom(ActiveRoom.Level, roomManager.ActiveRoomIndex);

            bool roomChanged = roomManager.ActiveRoomIndex != previousRoomIndex;
            Door arrivalDoor = null;
            if (roomChanged)
            {
                autopilot.Reset();
                arrivalDoor = ActiveRoom.Level.FindDoorTo(previousRoomIndex);
                doorInteraction.GuardArrival(arrivalDoor, PlayerBounds());
            }

            doorInteraction.StartArrivalCooldown();
            RefreshRoomCollision();
            camera.SnapTo(
                PlayerBounds(),
                roomManager.ActiveRoom.Level.WorldBounds);

            RefreshGameplayController();
            if (roomChanged)
            {
                TryOpenBossIntro(arrivalDoor);
            }
        }

        private void RefreshRoomCollision()
        {
            collisionManager.SetWorldBounds(ActiveRoom.Level.WorldBounds);
            collisionManager.BuildTree(ActiveRoom.GetCollisionObjects(Player));
        }

        private void TryOpenBossIntro(Door arrivalDoor)
        {
            if (bossIntroSeen || State != GameState.Gameplay || Player.Health <= 0 ||
                ActiveRoom.Level.Name != ArenaLayout.RoomName) return;

            foreach (IGameObject enemy in ActiveRoom.Enemies.Objects)
            {
                if (enemy is not Boss { IsDefeated: false } boss) continue;

                bossIntroSeen = true;
                bossIntroState.Open(arrivalDoor?.Bounds, boss.Center.ToPoint(),
                    ActiveRoom.Level.Blocks, ActiveRoom.Level.WorldBounds.Bottom);
                audio.PauseMusic();
                SetState(GameState.BossIntro, bossIntroState);
                return;
            }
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
