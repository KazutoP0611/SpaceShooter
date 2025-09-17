using Unity.VisualScripting;
using UnityEngine;

public class BulletShooter : MonoBehaviour
{
    [SerializeField] string FireActionString;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Vector3 spawnOffset;

    [Header("Power up Details")]
    [SerializeField] Transform leftShootingPoint;
    [SerializeField] Transform rightShootingPoint;

    [Header("Audio Details")]
    [SerializeField]  AudioSource audioSource;
    [SerializeField] AudioClip shootAudio;

    bool powerUp = false;

    private void Update()
    {
        CheckShoot();
    }

    void CheckShoot()
    {
        if (Input.GetButtonDown(FireActionString))
        {
            ShootHandle();
        }
    }

    void ShootHandle()
    {
        if (!powerUp)
        {
            Instantiate(
                bulletPrefab,
                transform.position + spawnOffset,
                Quaternion.identity
            );
        }
        else
        {
            Instantiate(
                bulletPrefab,
                leftShootingPoint.position,
                Quaternion.identity
            );

            Instantiate(
                bulletPrefab,
                rightShootingPoint.position,
                Quaternion.identity
            );
        }
        
        audioSource.PlayOneShot(shootAudio);
    }

    public void SetPowerUp(bool active)
    {
        powerUp = active;
    }

    
}
