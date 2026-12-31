using BoomBa.Grid;
using UnityEngine;

namespace BoomBa.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Sources")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Theme BGM (P08)")]
        public AudioClip battleBgm;
        public AudioClip[] grassBattleBgms;
        public AudioClip iceBattleBgm;

        [Header("SFX (100% Original APK .ogg)")]
        public AudioClip dropBombClip;
        public AudioClip throwBombClip;
        public AudioClip explosionClip;
        public AudioClip itemCollectClip;
        public AudioClip powerUpClip;
        public AudioClip shieldClip;
        public AudioClip healClip;
        public AudioClip jumpClip;
        public AudioClip bearTrapClip;
        public AudioClip amuletClip;
        public AudioClip radarClip;
        public AudioClip rescueClip;
        public AudioClip clearStageClip;
        public AudioClip caltropsClip;
        public AudioClip jumpBombClip;
        public AudioClip dustClip;
        public AudioClip zombieSkillClip;
        public AudioClip buttonClickClip;
        public AudioClip readyGoClip;
        public AudioClip winClip;
        public AudioClip loseClip;
        public AudioClip alertClip;
        public AudioClip openChestClip;
        public AudioClip levelUpClip;
        public AudioClip bombInvisibleClip;
        public AudioClip antiRadarClip;
        public AudioClip stealShieldClip;
        public AudioClip crabAttackClip;
        public AudioClip popsicleBreakerClip;
        public AudioClip lensClip;

        [Range(0f, 1f)] public float bgmVolume = 0.35f;
        [Range(0f, 1f)] public float sfxVolume = 0.85f;

        public AudioClip CurrentBgmClip => bgmSource != null ? bgmSource.clip : null;
        public static bool IsMusicEnabled => PlayerPrefs.GetInt("Music", 1) == 1;
        public static bool IsSfxEnabled => PlayerPrefs.GetInt("SFX", 1) == 1;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
                bgmSource.loop = true;
                bgmSource.playOnAwake = false;
            }
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }
        }

        private void Start()
        {
            PlayThemeBgm(GridManager.Instance != null ? GridManager.Instance.CurrentBackground : "Grass");
            PlaySfx(readyGoClip, 0.85f);
        }

        public void PlayThemeBgm(string themeName)
        {
            AudioClip chosen = battleBgm;
            string key = string.IsNullOrEmpty(themeName) ? "grass" : themeName.Trim().ToLowerInvariant();
            if (key == "ice" && iceBattleBgm != null)
            {
                chosen = iceBattleBgm;
            }
            else if (grassBattleBgms != null && grassBattleBgms.Length > 0)
            {
                chosen = grassBattleBgms[Random.Range(0, grassBattleBgms.Length)];
            }

            if (bgmSource != null && chosen != null)
            {
                bgmSource.clip = chosen;
                bgmSource.volume = bgmVolume;
                bgmSource.mute = !IsMusicEnabled;
                bgmSource.Play();
            }
        }

        public void ToggleMusic()
        {
            int next = IsMusicEnabled ? 0 : 1;
            PlayerPrefs.SetInt("Music", next);
            PlayerPrefs.Save();
            if (bgmSource != null) bgmSource.mute = (next == 0);
        }

        public void ToggleSfx()
        {
            int next = IsSfxEnabled ? 0 : 1;
            PlayerPrefs.SetInt("SFX", next);
            PlayerPrefs.Save();
            if (sfxSource != null)
            {
                sfxSource.mute = (next == 0);
                if (next == 0) sfxSource.Stop();
            }
        }

        public void PlaySfx(AudioClip clip, float volumeScale = 1f)
        {
            if (!IsSfxEnabled || clip == null || sfxSource == null) return;
            sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
        }

        public void PlayDropBomb() => PlaySfx(dropBombClip);
        public void PlayThrowBomb() => PlaySfx(throwBombClip);
        public void PlayExplosion() => PlaySfx(explosionClip);
        public void PlayItemCollect() => PlaySfx(itemCollectClip);
        public void PlayPowerUp() => PlaySfx(powerUpClip);
        public void PlayShield() => PlaySfx(shieldClip);
        public void PlayHeal() => PlaySfx(healClip);
        public void PlayJump() => PlaySfx(jumpClip);
        public void PlayBearTrap() => PlaySfx(bearTrapClip);
        public void PlayAmulet() => PlaySfx(amuletClip);
        public void PlayRadar() => PlaySfx(radarClip);
        public void PlayRescue() => PlaySfx(rescueClip);
        public void PlayClearStage()
        {
            if (bgmSource != null) bgmSource.Stop();
            PlaySfx(clearStageClip);
        }
        public void PlayCaltrops() => PlaySfx(caltropsClip);
        public void PlayJumpBomb() => PlaySfx(jumpBombClip);
        public void PlayDust() => PlaySfx(dustClip);
        public void PlayZombieSkill() => PlaySfx(zombieSkillClip);
        public void PlayButtonClick() => PlaySfx(buttonClickClip, 0.8f);
        public void PlayAlert() => PlaySfx(alertClip);
        public void PlayOpenChest() => PlaySfx(openChestClip);
        public void PlayLevelUp() => PlaySfx(levelUpClip);
        public void PlayBombInvisible() => PlaySfx(bombInvisibleClip);
        public void PlayAntiRadar() => PlaySfx(antiRadarClip);
        public void PlayStealShield() => PlaySfx(stealShieldClip);
        public void PlayCrabAttack() => PlaySfx(crabAttackClip);
        public void PlayPopsicleBreaker() => PlaySfx(popsicleBreakerClip);
        public void PlayLens() => PlaySfx(lensClip);

        public static string ResolveHeroSkillSfxName(int effectId)
        {
            return effectId switch
            {
                1 => "cuuthuong",
                2 => "lens",
                _ => string.Empty
            };
        }

        public static string ResolveTrapIdleAnim(int trapType)
        {
            return (trapType == 1 || trapType == 2) ? "Idle" : string.Empty;
        }

        public void PlayWin()
        {
            if (bgmSource != null) bgmSource.Stop();
            PlaySfx(winClip);
        }

        public void PlayLose()
        {
            if (bgmSource != null) bgmSource.Stop();
            PlaySfx(loseClip);
        }
    }
}
