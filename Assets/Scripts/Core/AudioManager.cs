using UnityEngine;
using System.Collections.Generic;

namespace SpiritLantern.Core
{
    /// <summary>
    /// Gestionnaire audio — utilise les 18 fichiers audio récupérés de l'APK original.
    /// Musiques : menu, gameplay, boss. SFX : 15 effets.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Musiques")]
        public AudioSource musicSource;
        public AudioSource bossMusicSource;
        public AudioSource sfxSource;

        private Dictionary<string, AudioClip> music = new Dictionary<string, AudioClip>();
        private Dictionary<string, AudioClip> sfx = new Dictionary<string, AudioClip>();

        private string currentMusic = "";

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        void Start()
        {
            LoadAudio();
        }

        void LoadAudio()
        {
            // Musiques (depuis Assets/Audio/Music/)
            music["menu"] = Resources.Load<AudioClip>("Audio/Music/menu_music");
            music["gameplay"] = Resources.Load<AudioClip>("Audio/Music/gameplay_music");
            music["boss"] = Resources.Load<AudioClip>("Audio/Music/boss_music");

            // SFX (depuis Assets/Audio/SFX/)
            string[] sfxNames = {
                "sfx_match", "sfx_swap", "sfx_select", "sfx_click",
                "sfx_bomb", "sfx_line", "sfx_fusion", "sfx_cascade",
                "sfx_special_create", "sfx_drop",
                "sfx_monster_hit", "sfx_monster_death",
                "sfx_spell", "sfx_victory", "sfx_defeat"
            };
            foreach (var name in sfxNames)
            {
                sfx[name] = Resources.Load<AudioClip>($"Audio/SFX/{name}");
            }
        }

        // ── Musique ──────────────────────────────────────

        public void PlayMusic(string name, float fadeTime = 0.5f)
        {
            if (!music.ContainsKey(name) || music[name] == null) return;
            if (currentMusic == name) return;

            currentMusic = name;
            if (musicSource.clip != null && fadeTime > 0)
            {
                StartCoroutine(FadeMusic(musicSource, music[name], fadeTime));
            }
            else
            {
                musicSource.clip = music[name];
                musicSource.loop = true;
                musicSource.Play();
            }
        }

        public void PlayMenuMusic() => PlayMusic("menu");
        public void PlayGameplayMusic() => PlayMusic("gameplay");
        public void PlayBossMusic() => PlayMusic("boss");

        public void StopMusic(float fadeTime = 0.5f)
        {
            currentMusic = "";
            if (fadeTime > 0)
                StartCoroutine(FadeOutMusic(musicSource, fadeTime));
            else
                musicSource.Stop();
        }

        // ── SFX ──────────────────────────────────────────

        public void PlaySFX(string name, float volume = 1f)
        {
            if (!sfx.ContainsKey(name) || sfx[name] == null) return;
            sfxSource.PlayOneShot(sfx[name], volume);
        }

        // Alias pratiques
        public void SFXMatch() => PlaySFX("sfx_match", 0.7f);
        public void SFXSwap() => PlaySFX("sfx_swap");
        public void SFXSelect() => PlaySFX("sfx_select", 0.5f);
        public void SFXClick() => PlaySFX("sfx_click", 0.5f);
        public void SFXBomb() => PlaySFX("sfx_bomb");
        public void SFXLine() => PlaySFX("sfx_line");
        public void SFXFusion() => PlaySFX("sfx_fusion");
        public void SFXCascade(int combo = 1) => PlaySFX("sfx_cascade", Mathf.Min(0.5f + combo * 0.1f, 1f));
        public void SFXSpecialCreate() => PlaySFX("sfx_special_create");
        public void SFXDrop() => PlaySFX("sfx_drop", 0.6f);
        public void SFXMonsterHit() => PlaySFX("sfx_monster_hit");
        public void SFXMonsterDeath() => PlaySFX("sfx_monster_death");
        public void SFXSpell() => PlaySFX("sfx_spell");
        public void SFXVictory() => PlaySFX("sfx_victory");
        public void SFXDefeat() => PlaySFX("sfx_defeat");

        // ── Fade helpers ─────────────────────────────────

        System.Collections.IEnumerator FadeMusic(AudioSource source, AudioClip newClip, float time)
        {
            float startVol = source.volume;
            float elapsed = 0;
            while (elapsed < time / 2)
            {
                elapsed += Time.deltaTime;
                source.volume = Mathf.Lerp(startVol, 0, elapsed / (time / 2));
                yield return null;
            }
            source.clip = newClip;
            source.loop = true;
            source.Play();
            elapsed = 0;
            while (elapsed < time / 2)
            {
                elapsed += Time.deltaTime;
                source.volume = Mathf.Lerp(0, startVol, elapsed / (time / 2));
                yield return null;
            }
            source.volume = startVol;
        }

        System.Collections.IEnumerator FadeOutMusic(AudioSource source, float time)
        {
            float startVol = source.volume;
            float elapsed = 0;
            while (elapsed < time)
            {
                elapsed += Time.deltaTime;
                source.volume = Mathf.Lerp(startVol, 0, elapsed / time);
                yield return null;
            }
            source.Stop();
            source.volume = startVol;
        }
    }
}
