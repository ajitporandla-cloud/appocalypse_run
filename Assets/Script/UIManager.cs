using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public Image ammoCounterImage;
    public Image powerupCounterImage;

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
}
