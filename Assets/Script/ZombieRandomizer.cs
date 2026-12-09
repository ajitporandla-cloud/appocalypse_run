using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ZombieRandomizer : MonoBehaviour
{
    [SerializeField] List<GameObject> zombieList;
    [SerializeField] GameObject zombieHair;
    Animator zombieAnimator;
    [SerializeField] ParticleSystem deathParticle;
    int currentZombieIndex;

    private void OnEnable()
    {
        zombieAnimator = this.GetComponent<Animator>();
        zombieAnimator.Play("Walk");
        SpawnZombie();
    }

    void SpawnZombie()
    {
        for (int i = 0; i < zombieList.Count; i++)
            zombieList[i].SetActive(false);

        currentZombieIndex = UnityEngine.Random.Range(0, zombieList.Count);
        zombieList[currentZombieIndex].SetActive(true);
        zombieHair.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("ZombieDetector"))
        {
            zombieAnimator.SetTrigger("Attack");
        }
        else if(other.CompareTag("ShootDetection"))
        {
            if(GameManager.instance.playerMovement.isjumping || GameManager.instance.totalAmmo == 0)
                return;

            GameManager.instance.playerMovement.shootParticle.SetActive(true);
            zombieList[currentZombieIndex].SetActive(false);
            zombieHair.SetActive(false);
            StartCoroutine(ShowParticle());

            if (GameManager.instance.totalAmmo > 0)
            {
                GameManager.instance.totalAmmo -= 1;
                UIManager.Instance.UpdateAmmoUI(-0.1f);
            }
        }
    }

    IEnumerator ShowParticle()
    {
        deathParticle.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        deathParticle.gameObject.SetActive(false);
        GameManager.instance.playerMovement.shootParticle.SetActive(false);
    }
}
