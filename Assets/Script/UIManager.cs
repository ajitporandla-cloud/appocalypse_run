using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System;
using NUnit.Framework;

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
    public List<Button> soundButton = new List<Button>();
    public Sprite muteSprite;
    public Sprite unmuteSprite;
    public bool isMute = false;
    private bool updateMuteSprite = false;
    float resetTime = 0;

    float worldUIPosY;
    float worldUICanvasPosY;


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

        worldUIPosY = ammoCounterImage.transform.position.y;
        worldUICanvasPosY = ammoCounterImage.transform.parent.position.y;
    }

    private void Update()
    {
        Vector3 worldCanvasPos = ammoCounterImage.transform.parent.position;
        worldCanvasPos.y = worldUICanvasPosY;
        ammoCounterImage.transform.parent.position = worldCanvasPos;

        Vector3 worldUIPosY = ammoCounterImage.transform.position;
        worldUIPosY.y = worldUICanvasPosY;
        ammoCounterImage.transform.position = worldUIPosY;
    }

    public void UpdateAmmoUI(float value)
    {
        if (ammoCounterImage.fillAmount <= 1)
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
        MusicManager.Instance.PlayPowerCollectAudio();
        GameManager.instance.isPowerupActive = true;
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
        MusicManager.Instance.PlayPowerEndAudio();
        GameManager.instance.isPowerupActive = false;
    }

    public void ShowDeathUI()
    {
        StartCoroutine(DeathUICoroutine());
    }

    IEnumerator DeathUICoroutine()
    {
        pauseButton.SetActive(false);
        distanceText.gameObject.SetActive(false);
        MusicManager.Instance.DeathSound();
        yield return new WaitForSeconds(2f);
        deathMenu.SetActive(true);
    }

    public void UpdateDistance()
    {
        GameManager.instance.totalDistance += 0.5f;
        distanceText.text = (int)GameManager.instance.totalDistance + " m";
    }

    public void OnMuteButtonDown()
    {
        if(isMute)
        {
            isMute = false;
            AudioListener.volume = 1f;
        }
        else
        {
            isMute = true;
            AudioListener.volume = 0f;
        }

        UpdateMuteSprite(isMute);
    }

    private void UpdateMuteSprite(bool mute)
    {
        for (int i = 0; i < soundButton.Count; i++)
        {
            if(mute)
                soundButton[i].GetComponent<Image>().sprite = muteSprite;
            else
                soundButton[i].GetComponent<Image>().sprite = unmuteSprite;
        }
    }
}

