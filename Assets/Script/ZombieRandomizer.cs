using UnityEngine;
using System.Collections.Generic;

public class ZombieRandomizer : MonoBehaviour
{
    [SerializeField] List<GameObject> zombieList;
    Animator zombieAnimator;

    private void OnEnable()
    {
        zombieAnimator = this.GetComponent<Animator>();
        zombieAnimator.Play("Walk");
        SpawnZombie();
    }

    private void Update()
    {
        //this.transform.LookAt(GameManager.instance.playerMovement.transform, new Vector3(0, Time.deltaTime, 0f));
    }

    void SpawnZombie()
    {
        for (int i = 0; i < zombieList.Count; i++)
            zombieList[i].SetActive(false);

        int random = UnityEngine.Random.Range(0, zombieList.Count);
        zombieList[random].SetActive(true);
    }

    void AnimationController()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("ZombieDetector"))
        {
            zombieAnimator.SetTrigger("Attack");
        }
        else if(other.CompareTag("ShootDetection"))
        {
            zombieAnimator.SetTrigger("Die");
            GameManager.instance.totalAmmo -= 1;
            UIManager.Instance.UpdateAmmoUI(-0.1f);
        }
    }
}
