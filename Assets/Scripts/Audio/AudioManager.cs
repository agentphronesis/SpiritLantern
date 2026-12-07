using UnityEngine;
using System.Collections.Generic;

namespace SpiritLantern.Audio
{
    /// <summary>
    /// Gestionnaire audio pour la musique et les effets sonores.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Musique")]
        public AudioClip MenuMusic;
        public AudioClip GameplayMusic;
        public AudioClip BossMusic;
        public AudioClip VictoryMusic;
        public AudioClip DefeatMusic;

        [Header("SFX")]
        public AudioClip SwapSFX;
        public AudioClip MatchSFX;
        public AudioClip CascadeSFX;
        public AudioClip BombSFX;
        public AudioClip LineSFX;
        public AudioClip SeekerSFX;
        public AudioClip ColorBombSFX;
        public AudioClip MegaBombSFX;
        public AudioClip MonsterHitSFX;
        public AudioClip MonsterDeathSFX;
        public AudioClip BossHitSFX;
        public AudioClip BossDeathSFX;
        public AudioClip SkillSFX;
        public AudioClip LevelUpSFX;
        public AudioClip DraftSFX;
        public AudioClip ClickSFX;
        public AudioClip SelectSFX;
        public AudioClip VictorySFX;
        public AudioClip DefeatSFX;

        [Header("Volumes")]
        [Range(0f, 1f)] public float MusicVolume = 0.7f;
        [Range(0f, 1f)] public float SFXVolume = 1.0f;

        private AudioSource _musicSource;
        private AudioSource _sfxSource;
        private Dictionary<string, AudioClip> _sfxCache;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.volume = MusicVolume;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.volume = SFXVolume;

            _sfxCache = new Dictionary<string, AudioClip>();
        }

        /// <summary>
        /// Joue une musique en boucle.
        /// </summary>
        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || _musicSource.clip == clip)
                return;

            _musicSource.clip = clip;
            _musicSource.Play();
        }

        public void PlayMenuMusic() => PlayMusic(MenuMusic);
        public void PlayGameplayMusic() => PlayMusic(GameplayMusic);
        public void PlayBossMusic() => PlayMusic(BossMusic);
        public void PlayVictoryMusic() => PlayMusic(VictoryMusic);
        public void PlayDefeatMusic() => PlayMusic(DefeatMusic);

        public void StopMusic()
        {
            _musicSource.Stop();
        }

        /// <summary>
        /// Joue un effet sonore.
        /// </summary>
        public void PlaySFX(AudioClip clip, float pitch = 1.0f)
        {
            if (clip == null)
                return;

            _sfxSource.pitch = pitch;
            _sfxSource.PlayOneShot(clip);
        }

        public void PlaySwapSFX() => PlaySFX(SwapSFX);
        public void PlayMatchSFX(int combo = 1)
        {
            // Augmente le pitch avec le combo pour un effet de montée
            float pitch = 1.0f + (combo - 1) * 0.1f;
            PlaySFX(MatchSFX, pitch);
        }
        public void PlayCascadeSFX() => PlaySFX(CascadeSFX);
        public void PlayBombSFX() => PlaySFX(BombSFX);
        public void PlayLineSFX() => PlaySFX(LineSFX);
        public void PlaySeekerSFX() => PlaySFX(SeekerSFX);
        public void PlayColorBombSFX() => PlaySFX(ColorBombSFX);
        public void PlayMegaBombSFX() => PlaySFX(MegaBombSFX);
        public void PlayMonsterHitSFX() => PlaySFX(MonsterHitSFX);
        public void PlayMonsterDeathSFX() => PlaySFX(MonsterDeathSFX);
        public void PlayBossHitSFX() => PlaySFX(BossHitSFX);
        public void PlayBossDeathSFX() => PlaySFX(BossDeathSFX);
        public void PlaySkillSFX() => PlaySFX(SkillSFX);
        public void PlayLevelUpSFX() => PlaySFX(LevelUpSFX);
        public void PlayDraftSFX() => PlaySFX(DraftSFX);
        public void PlayClickSFX() => PlaySFX(ClickSFX);
        public void PlaySelectSFX() => PlaySFX(SelectSFX);
        public void PlayVictorySFX() => PlaySFX(VictorySFX);
        public void PlayDefeatSFX() => PlaySFX(DefeatSFX);

        public void SetMusicVolume(float volume)
        {
            MusicVolume = Mathf.Clamp01(volume);
            _musicSource.volume = MusicVolume;
        }

        public void SetSFXVolume(float volume)
        {
            SFXVolume = Mathf.Clamp01(volume);
            _sfxSource.volume = SFXVolume;
        }
    }
}
