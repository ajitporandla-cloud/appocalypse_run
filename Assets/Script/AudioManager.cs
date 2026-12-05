using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Tracks")]
    public AudioClip menuMusic;
    public AudioClip gameMusic;

    [Header("Settings")]
    public string menuSceneName = "MainMenu";   // must match your scene name
    [Range(0f, 1f)] public float volume = 0.4f;

    private AudioSource source;

    void Awake()
    {
        // Keep only one MusicManager, even if each scene has one
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;   // 2D sound
        source.volume = volume;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        if (Instance != this) return;
        PlayForScene(SceneManager.GetActiveScene().name);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != this) return;
        PlayForScene(scene.name);
    }

    void PlayForScene(string sceneName)
    {
        AudioClip target = (sceneName == menuSceneName) ? menuMusic : gameMusic;

        // Already playing this track, so don't restart it
        if (source.clip == target && source.isPlaying) return;

        source.clip = target;
        if (target != null) source.Play();
        else source.Stop();
    }

    // Optional controls
    public void Pause() { source.Pause(); }
    public void Resume() { source.UnPause(); }
    public void SetVolume(float v)
    {
        volume = Mathf.Clamp01(v);
        source.volume = volume;
    }
}