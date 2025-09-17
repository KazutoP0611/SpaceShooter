using System;
using UnityEngine;

public class Falling : MonoBehaviour
{
    public delegate void OnDestroyCallback(GameObject gameObject);
    OnDestroyCallback onDestroyCallback;

    [Header("Fall Settings")]
    [SerializeField] float decreaseY;
    [SerializeField] float speed;

    [Header("Destroy Settings")]
    [SerializeField] float destroyAtHeight;


    public void Init(OnDestroyCallback OnDestroyCallback)
    {
        onDestroyCallback = OnDestroyCallback;
    }

    void Update()
    {
        transform.position -= new Vector3(0, decreaseY * speed * Time.deltaTime, 0);

        if (transform.position.y < destroyAtHeight)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        onDestroyCallback?.Invoke(gameObject);
    }
}
