using Mirror;
using UnityEngine;

public class Snowball : MonoBehaviour
{
    private float timeRemaining = 0f;

    [SerializeField] float timer = 10f;

    [SerializeField] GameObject snowballMesh;
    [SerializeField] GameObject snowballEffect;
    [SerializeField] SphereCollider coll;

    Rigidbody rb;

    private bool timerFinished = false;
    private void OnEnable()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }
        timeRemaining = timer;
        timerFinished = false;
        snowballMesh.SetActive(true);
        coll.enabled = true;
    }

    void Update()
    {
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
        }
        else
        {
            timeRemaining = 0;

            if (!timerFinished)
            {
                snowballMesh.SetActive(false);
                snowballEffect.SetActive(true);
                rb.isKinematic = true;
                coll.enabled = false;
                timerFinished = true;
            }
        }

        if (timerFinished && snowballEffect.gameObject.activeSelf == false)
        {
            DestroySelf();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Respawn"))
        {
            snowballMesh.SetActive(false);
            snowballEffect.SetActive(true);
            rb.isKinematic = true;
            coll.enabled = false;
            timerFinished = true;
        }
    }

    [Server]
    void DestroySelf()
    {
        // return to prefab pool
        NetworkServer.UnSpawn(gameObject);
        SnowballPool.singleton.Return(gameObject);
    }
}
