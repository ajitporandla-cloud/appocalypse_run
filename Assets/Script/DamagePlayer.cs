using UnityEngine;

public class DamagePlayer : MonoBehaviour
{
    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            if (GameManager.instance.playerMovement.GetComponent<PlayerPowerUpController>().isShieldActive) return;

            GameManager.instance.isDeath = true;
            GameManager.instance.playerMovement.GetComponent<Animator>().SetTrigger("Death");
            GameManager.instance.playerMovement.playerCollisionVFX.Play();
            gameObject.SetActive(false);
            UIManager.Instance.ShowDeathUI();
        }
    } 
}
