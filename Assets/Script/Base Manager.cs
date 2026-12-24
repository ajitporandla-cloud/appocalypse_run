using System.Collections.Generic;
using UnityEngine;

public class BaseManager : MonoBehaviour
{
    public Transform nextBasePosition;
    public bool isPooled = false;
    public GameObject trigger;
    public Transform obstacleParent;
    public Transform zombieParent;
    public Transform powerupPos;
    public Transform collectableParent;
    
    GameObject powerupObj;
    int powerupNumber;

    private void OnEnable()
    {        
        if (trigger != null)
        {
            trigger.SetActive(true);
        }

        GeneratePowerUp();
        EnableCollectables();
        EnableObstacles();
    }

    private void GeneratePowerUp()
    {
        if (GameManager.instance.isPowerupActive) return;

        if(powerupObj != null)
            Destroy(powerupObj);

        int generatePowerup = UnityEngine.Random.Range(0,4);
        if(generatePowerup == 0 || GameManager.instance == null)
            return;

        if (generatePowerup == 1 && GameManager.instance != null)
        {
            powerupNumber = UnityEngine.Random.Range(0, GameManager.instance.powerupPrefab.Count);
            powerupObj = Instantiate(GameManager.instance.powerupPrefab[powerupNumber],
                            powerupPos.position, Quaternion.identity);
            powerupObj.transform.parent = collectableParent;
        }
    }

    void EnableCollectables()
    { 
        if(isPooled)
        {
            for (int i = 0; i < collectableParent.childCount; i++)
                collectableParent.GetChild(i).gameObject.SetActive(true);
        }
    }

    void EnableObstacles()
    {
        for (int i = 0; i < obstacleParent.childCount; i++)
            obstacleParent.GetChild(i).gameObject.SetActive(true);

        for (int i = 0; i < zombieParent.childCount; i++)
        {
            zombieParent.GetChild(i).gameObject.SetActive(true);

            if (zombieParent.GetChild(i).GetComponent<ZombieRandomizer>() != null)
                zombieParent.GetChild(i).GetComponent<BoxCollider>().enabled = true;
        }
    }
}
