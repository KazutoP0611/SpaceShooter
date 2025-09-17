using UnityEngine;

public class EarthController : MonoBehaviour
{
    //public int earthHealth;

    private GameController gameController;

    private void Start()
    {
        gameController = FindFirstObjectByType<GameController>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);

            gameController.UpdateEarthHealth(-1);
        }
    }
}
