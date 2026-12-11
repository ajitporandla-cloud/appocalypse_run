using UnityEngine;

public enum PowerUpType
{
    SpeedBoost,
    Shield,
    CoinMagnet,
    DoubleCoins
}

public class PowerUp : MonoBehaviour
{
    public PowerUpType type;       // Type of power-up
    public float duration = 5f;    // Duration in seconds

    private void OnTriggerEnter(Collider other)
    {
        // Check if player collided
        if (other.CompareTag("Player"))
        {
            PlayerPowerUpController controller = other.GetComponent<PlayerPowerUpController>();
            if (controller != null)
            {
                controller.ActivatePowerUp(type, duration);
                UIManager.Instance.StartPowerUpTimer();
            }

            // Destroy pickup after activation
            Destroy(gameObject);
        }
    }
}
