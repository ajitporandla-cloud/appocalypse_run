using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using System;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public Image ammoCounterImage;
    public Image powerupCounterImage;
    public GameObject mainMenuCamera;
    public GameObject gameCamera;
    public GameObject mainMenuCanvas;
    public GameObject gameCanvas;
    public GameObject pauseMenu;
    public GameObject deathMenu;
    public GameObject pauseButton;
    public TextMeshProUGUI distanceText;
    float resetTime = 0;

    void Start()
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

    public void UpdateAmmoUI(float value)
    {
        if (ammoCounterImage.fillAmount < 1)
            ammoCounterImage.fillAmount += value;
    }

    public void OnPlay()
    {
        mainMenuCamera.SetActive(false);
        mainMenuCanvas.SetActive(false);
        gameCamera.SetActive(true);
        gameCanvas.SetActive(true);

        GameManager.instance.isMenu = false;
    }

    public void OnPause()
    {
        Time.timeScale = 0f;
        GameManager.instance.isPaused = true;
        pauseMenu.SetActive(true);
        pauseButton.SetActive(false);
    }

    public void OnResume()
    {
        Time.timeScale = 1f;
        GameManager.instance.isPaused = false;
        pauseMenu.SetActive(false);
        pauseButton.SetActive(true);
    }

    public void OnQuit()
    {
        if (MusicManager.Instance != null)
            DestroyImmediate(MusicManager.Instance.gameObject);

        if (GameManager.instance != null)
            DestroyImmediate(GameManager.instance.gameObject);

        if (UIManager.Instance != null)
            DestroyImmediate(UIManager.Instance.gameObject);

        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public void StartPowerUpTimer()
    {
        powerupCounterImage.fillAmount = 1f;
        StartCoroutine(ReduceToZeroOverTime(1f, 5f));
    }

    IEnumerator ReduceToZeroOverTime(float startValue, float timeToZero)
    {
        float elapsedTime = 0f;

        while (elapsedTime < timeToZero)
        {
            elapsedTime += Time.deltaTime;
            powerupCounterImage.fillAmount = Mathf.Lerp(startValue, 0f, elapsedTime / timeToZero);

            yield return null;
        }

        powerupCounterImage.fillAmount = 0f;
    }

    public void ShowDeathUI()
    {
        StartCoroutine(DeathUICoroutine());
    }

    IEnumerator DeathUICoroutine()
    {
        pauseButton.SetActive(false);
        yield return new WaitForSeconds(1f);
        deathMenu.SetActive(true);
    }

    public void UpdateDistance()
    {
        distanceText.text = (int)Time.time + " m";
    }
}

