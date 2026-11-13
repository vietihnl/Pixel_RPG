using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("--- AUDIO SOURCES ---")]
    [SerializeField] private AudioSource effectAudioSource;
    [SerializeField] private AudioSource defaultAudioSource;
    [SerializeField] private AudioSource bossAudioSource;

    [Header("--- BACKGROUND MUSIC (NHẠC NỀN) ---")]
    [Tooltip("Nhạc nền mặc định của màn chơi")]
    [SerializeField] private AudioClip defaultBgmClip;
    [Tooltip("Nhạc nền khi đối đầu với Boss")]
    [SerializeField] private AudioClip bossBgmClip;
    [Tooltip("Nhạc nền / Fanfare ăn mừng khi chiến thắng (End Game)")]
    [SerializeField] private AudioClip victoryBgmClip;
    [Tooltip("Tự động phát nhạc nền khi màn chơi bắt đầu")]
    [SerializeField] private bool playBgmOnStart = true;
    [Range(0f, 1f)] [SerializeField] private float bgmVolume = 0.5f;

    [Header("--- SOUND EFFECTS (HIỆU ỨNG ÂM THANH) ---")]
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip reloadClip;
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip gateClip;
    [SerializeField] private AudioClip victoryClip;
    [SerializeField] private AudioClip gameOverClip;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.8f;

    private void Awake()
    {
        // Singleton pattern: Đảm bảo chỉ tồn tại một AudioManager duy nhất trong toàn game
        if (Instance == null)
        {
            Instance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        AudioListener.volume = 1f; // Đảm bảo âm lượng tổng luôn bật
        SetupAudioSources();
    }

    private void Start()
    {
        if (playBgmOnStart)
        {
            PlayDefaultAudio();
        }
    }

    private void SetupAudioSources()
    {
        // 1. EffectAudioSource
        if (effectAudioSource == null)
        {
            Transform t = transform.Find("EffectAudioSource");
            if (t != null) effectAudioSource = t.GetComponent<AudioSource>();
            if (effectAudioSource == null)
            {
                GameObject obj = new GameObject("EffectAudioSource");
                obj.transform.SetParent(transform);
                effectAudioSource = obj.AddComponent<AudioSource>();
            }
        }
        effectAudioSource.loop = false;
        effectAudioSource.playOnAwake = false;
        effectAudioSource.volume = sfxVolume;

        // 2. DefaultAudioSource (BGM bản đồ)
        if (defaultAudioSource == null)
        {
            Transform t = transform.Find("DefaultAudioSource");
            if (t != null) defaultAudioSource = t.GetComponent<AudioSource>();
            if (defaultAudioSource == null)
            {
                GameObject obj = new GameObject("DefaultAudioSource");
                obj.transform.SetParent(transform);
                defaultAudioSource = obj.AddComponent<AudioSource>();
            }
        }
        defaultAudioSource.loop = true;
        defaultAudioSource.playOnAwake = false;
        defaultAudioSource.volume = bgmVolume;

        // Nếu defaultBgmClip đã được gán trên Inspector hoặc trên AudioSource thì giữ nguyên
        if (defaultBgmClip == null && defaultAudioSource.clip != null)
        {
            defaultBgmClip = defaultAudioSource.clip;
        }
        else if (defaultBgmClip != null)
        {
            defaultAudioSource.clip = defaultBgmClip;
        }

        // 3. BossAudioSource
        if (bossAudioSource == null)
        {
            Transform t = transform.Find("BossAudioSource");
            if (t != null) bossAudioSource = t.GetComponent<AudioSource>();
            if (bossAudioSource == null)
            {
                GameObject obj = new GameObject("BossAudioSource");
                obj.transform.SetParent(transform);
                bossAudioSource = obj.AddComponent<AudioSource>();
            }
        }
        bossAudioSource.loop = true;
        bossAudioSource.playOnAwake = false;
        bossAudioSource.volume = bgmVolume;

        if (bossBgmClip == null && bossAudioSource.clip != null)
        {
            bossBgmClip = bossAudioSource.clip;
        }
        else if (bossBgmClip != null)
        {
            bossAudioSource.clip = bossBgmClip;
        }
    }

    // =========================================================
    // HỆ THỐNG PHÁT NHẠC NỀN (BGM)
    // =========================================================

    public void PlayDefaultAudio()
    {
        if (bossAudioSource != null && bossAudioSource.isPlaying)
        {
            bossAudioSource.Stop();
        }

        if (defaultAudioSource != null)
        {
            // Kiểm tra clip mặc định
            if (defaultBgmClip != null)
            {
                if (defaultAudioSource.clip != defaultBgmClip)
                {
                    defaultAudioSource.clip = defaultBgmClip;
                }
            }
            else if (defaultAudioSource.clip != null)
            {
                defaultBgmClip = defaultAudioSource.clip;
            }

            defaultAudioSource.volume = bgmVolume > 0f ? bgmVolume : 0.5f;
            defaultAudioSource.loop = true;
            defaultAudioSource.mute = false;

            if (defaultAudioSource.clip != null && !defaultAudioSource.isPlaying)
            {
                defaultAudioSource.Play();
                Debug.Log($"[AudioManager] Đang phát BGM: '{defaultAudioSource.clip.name}' (Volume: {defaultAudioSource.volume})");
            }
        }
    }

    public void PlayBossAudio()
    {
        if (defaultAudioSource != null && defaultAudioSource.isPlaying)
        {
            defaultAudioSource.Stop();
        }

        if (bossAudioSource != null)
        {
            if (bossBgmClip != null && bossAudioSource.clip != bossBgmClip)
            {
                bossAudioSource.clip = bossBgmClip;
            }

            bossAudioSource.volume = bgmVolume > 0f ? bgmVolume : 0.5f;
            bossAudioSource.loop = true;
            bossAudioSource.mute = false;

            if (bossAudioSource.clip != null && !bossAudioSource.isPlaying)
            {
                bossAudioSource.Play();
                Debug.Log($"[AudioManager] Đang phát Boss BGM: '{bossAudioSource.clip.name}'");
            }
        }
    }

    public void PlayBGM(AudioClip clip, bool loop = true)
    {
        if (clip == null) return;

        if (bossAudioSource != null && bossAudioSource.isPlaying) bossAudioSource.Stop();

        if (defaultAudioSource != null)
        {
            defaultAudioSource.clip = clip;
            defaultAudioSource.loop = loop;
            defaultAudioSource.volume = bgmVolume;
            defaultAudioSource.mute = false;
            defaultAudioSource.Play();
        }
    }

    public void PlayVictorySound()
    {
        StopAudioGame();

        if (victoryBgmClip != null && defaultAudioSource != null)
        {
            defaultAudioSource.clip = victoryBgmClip;
            defaultAudioSource.loop = false;
            defaultAudioSource.volume = bgmVolume;
            defaultAudioSource.Play();
        }
        else if (victoryClip != null && effectAudioSource != null)
        {
            effectAudioSource.PlayOneShot(victoryClip, sfxVolume);
        }
    }

    public void StopAudioGame()
    {
        if (defaultAudioSource != null) defaultAudioSource.Stop();
        if (bossAudioSource != null) bossAudioSource.Stop();
    }

    public void PauseBGM()
    {
        if (defaultAudioSource != null && defaultAudioSource.isPlaying) defaultAudioSource.Pause();
        if (bossAudioSource != null && bossAudioSource.isPlaying) bossAudioSource.Pause();
    }

    public void ResumeBGM()
    {
        if (defaultAudioSource != null && !defaultAudioSource.isPlaying && defaultAudioSource.clip != null) defaultAudioSource.UnPause();
        if (bossAudioSource != null && !bossAudioSource.isPlaying && bossAudioSource.clip != null) bossAudioSource.UnPause();
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        if (defaultAudioSource != null) defaultAudioSource.volume = bgmVolume;
        if (bossAudioSource != null) bossAudioSource.volume = bgmVolume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (effectAudioSource != null) effectAudioSource.volume = sfxVolume;
    }

    // =========================================================
    // HỆ THỐNG PHÁT HIỆU ỨNG ÂM THANH (SFX)
    // =========================================================

    public void PlayShootSound()
    {
        PlayEffect(shootClip);
    }

    public void PlayReloadSound()
    {
        PlayEffect(reloadClip);
    }

    public void PlayCoinSound()
    {
        PlayEffect(coinClip);
    }

    public void PlayGateSound()
    {
        PlayEffect(gateClip != null ? gateClip : coinClip);
    }

    public void PlayGameOverSound()
    {
        StopAudioGame();
        if (gameOverClip != null)
        {
            PlayEffect(gameOverClip);
        }
    }

    public void PlayEffect(AudioClip clip)
    {
        if (effectAudioSource != null && clip != null)
        {
            effectAudioSource.PlayOneShot(clip, sfxVolume);
        }
    }

    // Tự động kích hoạt và duy trì AudioManager qua mọi Scene
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitAudioManagerBootstrap()
    {
        EnsureAudioManagerExists();

        // Lắng nghe mỗi khi load scene mới để đảm bảo nhạc luôn tiếp tục phát
        SceneManager.sceneLoaded += (scene, mode) =>
        {
            EnsureAudioManagerExists();
            if (Instance != null && Instance.playBgmOnStart)
            {
                Instance.PlayDefaultAudio();
            }
        };
    }

    public static void EnsureAudioManagerExists()
    {
        if (Instance == null)
        {
            AudioManager existing = Object.FindFirstObjectByType<AudioManager>();
            if (existing != null)
            {
                Instance = existing;
                return;
            }

            GameObject prefab = Resources.Load<GameObject>("AudioManager");
            if (prefab != null)
            {
                GameObject obj = Object.Instantiate(prefab);
                obj.name = "AudioManager";
                Instance = obj.GetComponent<AudioManager>();
                Debug.Log("[AudioManager] Đã sinh tự động từ Resources/AudioManager.prefab");
            }
            else
            {
                GameObject obj = new GameObject("AudioManager");
                Instance = obj.AddComponent<AudioManager>();
                Debug.Log("[AudioManager] Đã tự tạo GameObject AudioManager");
            }
        }
    }
}
