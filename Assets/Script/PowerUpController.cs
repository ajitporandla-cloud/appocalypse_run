using UnityEngine;
using System.Collections;
using UnityEngine.UI;

/// <summary>
/// Handles active power-ups for the player.
/// Attach this to your Player GameObject.
/// </summary>
public class PlayerPowerUpController : MonoBehaviour
{
    private bool isSpeedBoostActive;
    public bool isShieldActive;
    private bool isCoinMagnetActive;
    public Movement playerMovement; // Reference to the player's movement script
    public GameObject MagnetRange; // Reference to the magnet range GameObject
    private float originalSpeed;
    private float originalSideSpeed; // Store original side speed if needed
    private float boostedSideSpeed; // Example boosted side speed
    private float boostedSpeed; // Example boosted speed
    public GameObject shieldVisual; // Reference to shield visual GameObject
    public Image ammoCountImage;
    public Image powerupImage;

    private void Start()
    {
        MagnetRange.SetActive(false);
        shieldVisual.SetActive(false);
    }

    /// <summary>
    /// Activates a power-up with a given duration.
    /// </summary>
    public void ActivatePowerUp(PowerUpType type, float duration)
    {
        StopCoroutine(nameof(PowerUpTimer)); // Prevent overlapping timers for same type
        StartCoroutine(PowerUpTimer(type, duration));
    }

    /// <summary>
    /// Timer coroutine for power-up effects.
    /// </summary>
    private IEnumerator PowerUpTimer(PowerUpType type, float duration)
    {
        switch (type)
        {
            case PowerUpType.SpeedBoost:
                originalSpeed = playerMovement.speed;
                originalSideSpeed = playerMovement.sideSpeed;
                isSpeedBoostActive = true;
                playerMovement.speed = playerMovement.speed * 1.5f;
                playerMovement.sideSpeed = playerMovement.sideSpeed * 1.25f; // Apply boosted side speed
                break;

            case PowerUpType.Shield:
                isShieldActive = true;
                shieldVisual.SetActive(true); // Enable shield visual
                break;

            case PowerUpType.CoinMagnet:
                isCoinMagnetActive = true;
                MagnetRange.SetActive(true); // Enable magnet range
                break;
        }

        yield return new WaitForSeconds(duration);

        // Reset after duration
        switch (type)
        {
            case PowerUpType.SpeedBoost:
                isSpeedBoostActive = false;
                playerMovement.speed = originalSpeed;
                playerMovement.sideSpeed = originalSideSpeed;
                break;

            case PowerUpType.Shield:
                isShieldActive = false;
                shieldVisual.SetActive(false); // Disable shield visual
                break;

            case PowerUpType.CoinMagnet:
                isCoinMagnetActive = false;
                MagnetRange.SetActive(false); // Disable magnet range
                break;
        }
    }

    // Example: check shield before taking damage
    public bool CanTakeDamage()
    {
        return !isShieldActive;
    }

    // Example: coin magnet logic
    public bool IsMagnetActive()
    {
        return isCoinMagnetActive;
    }
}
