using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;
    [SerializeField] AudioSource audioSource;
    [SerializeField] private AudioClip gunshotAudio;
    [SerializeField] private AudioClip footstepAudio;
    [SerializeField] private AudioClip laneshiftAudio;
    [SerializeField] private AudioClip deathAudio;

    private void Start()
    {
        if (Instance == true)
        {
            DestroyImmediate(gameObject);
            return;
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void OnEnable()
    {
        AudioListener.volume = 1f;
    }

    public void PlayGunShotSound()
    {
        audioSource.PlayOneShot(gunshotAudio);
    }

    public void PlayFootStepSound()
    {
        audioSource.PlayOneShot(footstepAudio);
    }

    public void LaneShiftSound()
    {
        audioSource.PlayOneShot(laneshiftAudio);
    }

    public void DeathSound()
    {
        audioSource.PlayOneShot(deathAudio);
    }
}