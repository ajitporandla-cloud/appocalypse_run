
using UnityEngine;

public class CoinCollection : MonoBehaviour
{
    //public GameObject collectEffect;
    CoinManager coinManager;
    [SerializeField] Vector3 initPos;
    bool isMagnetized;
    bool collected = false;
    bool hasMoved = false;

    private void Start()
    {
        coinManager = FindFirstObjectByType<CoinManager>();
    }

    private void OnEnable()
    {
        if(hasMoved)
        {
            isMagnetized = false;
            this.transform.localPosition = initPos;
            hasMoved = false;
        }
    }

    private void Update()
    {
        if(isMagnetized)
        {
            this.transform.position = Vector3.MoveTowards(this.transform.position, GameManager.instance.playerMovement.transform.position, 
                Time.deltaTime * 25f);

            if(Vector3.Distance(this.transform.position, GameManager.instance.playerMovement.transform.position) <= 0.01f)
            {
                isMagnetized = false;
                this.gameObject.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;
            GameManager.instance.totalAmmo += 1;
            UIManager.Instance.UpdateAmmoUI(0.1f);

            //if (collectEffect != null)
            //{
            //    GameObject effect = Instantiate(collectEffect, transform.position, Quaternion.identity);
            //    coinManager.AddCoin(1);
            //    Destroy(effect, 3f);
            //}

            this.gameObject.SetActive(false);
        }
        else if(other.CompareTag("Magnet"))
        {
            initPos = this.transform.localPosition;
            hasMoved = true;
            isMagnetized = true;
        }      
    }
}
