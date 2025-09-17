using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float yValue;

    Vector3 direction = Vector3.zero;

    private void Start()
    {
        GameObject player = FindFirstObjectByType<PlayerController>().gameObject;
        direction = (player.transform.position - gameObject.transform.position).normalized;

        transform.up = direction;
    }

    private void Update()
    {
        gameObject.transform.position += direction * speed * Time.deltaTime;

        if (transform.position.y < yValue)
            Destroy(gameObject);
    }
}
