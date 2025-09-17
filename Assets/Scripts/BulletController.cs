using Unity.VisualScripting;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float maxYPoint;

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(
            transform.position.x,
            transform.position.y + Time.deltaTime * speed,
            transform.position.z
        );

        if (transform.position.y > maxYPoint)
            Destroy(gameObject);
    }
}
