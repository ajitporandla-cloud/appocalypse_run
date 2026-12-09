using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public Image ammoCounterImage;
    public Image powerupCounterImage;
    public GameObject mainMenuCamera;
    public GameObject gameCamera;
    public GameObject mainMenuCanvas;
    public GameObject gameCanvas;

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
}

