using Unity.VisualScripting;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Fall Settings")]
    public float rotateSpeed;
    

    [Header("Destroy Settings")]
    //[SerializeField] float destroyAtHeight;
    [SerializeField] AudioClip destroyAudio;
    [SerializeField] GameObject explodeParticle;

    [Header("Point Settings")]
    [SerializeField] int gainPoint;
    //public int Point { get { return gainPoint; } }

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Bullet"))
        {
            GameController gameController = FindFirstObjectByType<GameController>();
            if (gameController)
            {
                gameController.AddScore(gainPoint);
            }

            gameObject.GetComponent<BoxCollider2D>().enabled = false;
            gameObject.GetComponent<SpriteRenderer>().enabled = false;

            audioSource.PlayOneShot(destroyAudio);
            Instantiate(explodeParticle, transform.position, Quaternion.Euler(90, 0, 0));

            Destroy(collision.gameObject);
            Destroy(gameObject, 2.0f);
        }
    }
}
