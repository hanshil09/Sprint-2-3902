using Microsoft.Xna.Framework;

namespace ArmadilloGame.Core;

internal sealed partial class GameAudio
{
    private float unlockMusicSeconds;

    public void PlayWeaponUnlock(WeaponKind weapon)
    {
        GameSound sound;
        switch (weapon)
        {
            case WeaponKind.Pistol:
                sound = GameSound.PistolUnlock;
                break;
            case WeaponKind.Shotgun:
                sound = GameSound.ShotgunUnlock;
                break;
            case WeaponKind.Molotov:
                sound = GameSound.MolotovUnlock;
                break;
            default:
                return;
        }
        unlockMusicSeconds = (float)effects[sound].Duration.TotalSeconds + 0.25f;
        if (music != null)
        {
            music.Volume = 0.06f;
        }
        Play(sound);
    }

    // Runs even while the unlock card pauses gameplay, restoring music after the voice.
    public void UpdateUnlockMusic(GameTime time)
    {
        if (unlockMusicSeconds <= 0 || music == null)
        {
            return;
        }
        unlockMusicSeconds -= (float)time.ElapsedGameTime.TotalSeconds;
        if (unlockMusicSeconds <= 0)
        {
            music.Volume = 0.22f;
        }
    }
}
