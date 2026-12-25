using UnityEngine;

public class BulletShooter : MonoBehaviour
{
    public GameObject bulletPrefab;

    public Transform leftFirePoint;
    public Transform rightFirePoint;

    public float bulletSpeed = 50f;

    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger))
        {
            Shoot(leftFirePoint);
            PlayShootSE();
        }

        if (OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
        {
            Shoot(rightFirePoint);
            PlayShootSE();
        }
    }

    void PlayShootSE()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayShootSE();
        }
        else if (StartSceneManager.Instance != null)
        {
            StartSceneManager.Instance.PlayShootSE();
        }
    }

    void Shoot(Transform firePoint)
    {
        GameObject bullet =
            Instantiate(
                bulletPrefab,
                firePoint.position,
                firePoint.rotation);

        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        rb.linearVelocity =
            firePoint.forward * bulletSpeed;
    }
}