
using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    [Header("Coin UI")]
    public TMP_Text coinCounterText;

    [Header("Coin Collection Sound")]
    public AudioClip coinSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private int coins = 0;
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    void Start()
    {
        UpdateCoinUI();
    }

    public void AddCoin(int amount)
    {
        coins += amount;

        UpdateCoinUI();
        PlayCoinSound();
    }

    void PlayCoinSound()
    {
        if (coinSound != null)
        {
            audioSource.PlayOneShot(coinSound, soundVolume);
        }
    }

    void UpdateCoinUI()
    {
        if (coinCounterText != null)
        {
            coinCounterText.text = "Coins: " + coins;
        }
    }
}
