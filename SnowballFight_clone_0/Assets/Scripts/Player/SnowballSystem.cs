using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class SnowballSystem : MonoBehaviour
{
    //Bullet prefab
    [SerializeField] GameObject bullet;

    //Bullet forces
    [SerializeField] float shootForce, upwardForce;

    //Stats
    [SerializeField] int damage;
    [SerializeField] float timeBetweenShooting, spread, reloadTime, timeBetweenShots;
    [SerializeField] int magSize, bulletsPerTap;
    [SerializeField] bool allowButtonHold;

    public int bulletsLeft, bulletsShot;

    //Bools
    public bool shooting, readyToShoot, reloading;

    //References
    [SerializeField] Camera fpsCamera;
    [SerializeField] Transform attackPoint;
    private RaycastHit rayHit;
    [SerializeField] LayerMask whatIsEnemy;

    private void Awake()
    {
        bulletsLeft = magSize; //remove, only for testing
        readyToShoot = true;
    }

    private void Update()
    {
        if (readyToShoot && shooting && !reloading && bulletsLeft > 0)
        {
            bulletsShot = 0;
            Shoot();
        }

        if (readyToShoot && shooting && !reloading && bulletsLeft <= 0) //remove, only for testing
        {
            Reload();
        }
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (context.performed && allowButtonHold == false)
        {
            shooting = true;
        }
        if (context.canceled && allowButtonHold == false)
        {
            shooting = false;
        }
    }

    private void Shoot()
    {
        readyToShoot = false;

        //Find point
        Ray ray = fpsCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        //If ray hit something
        Vector3 targetPoint;
        if (Physics.Raycast(ray, out hit))
        {
            targetPoint = hit.point;
        }
        else //Shot in air
        {
            targetPoint = ray.GetPoint(75);
        }

        //Calculate direction
        Vector3 directionWoutSpread = targetPoint - attackPoint.position;

        //Calculate spread
        float x = Random.Range(-spread, spread);
        float y = Random.Range(-spread, spread);

        //Calculate with spread
        Vector3 directionWSpread = directionWoutSpread + new Vector3(x, y, 0);

        //Spawn bullet
        GameObject currentBullet = Instantiate(bullet, attackPoint.position, Quaternion.identity);

        //add force
        currentBullet.GetComponent<Rigidbody>().AddForce(directionWSpread.normalized * shootForce, ForceMode.Impulse);
        currentBullet.GetComponent<Rigidbody>().AddForce(fpsCamera.transform.up * upwardForce, ForceMode.Impulse);

        //Add small cam shake here

        bulletsLeft--;
        bulletsShot++;

        Invoke("ResetShot", timeBetweenShooting);

        if (bulletsShot < bulletsPerTap && bulletsLeft > 0)
        {
            Invoke("Shoot", timeBetweenShots);
        }
    }

    private void ResetShot()
    {
        readyToShoot = true;
    }

    private void Reload()
    {
        reloading = true;
        Invoke("ReloadFinish", reloadTime);
    }

    private void ReloadFinish()
    {
        bulletsLeft = magSize;
        reloading = false;
    }
}
