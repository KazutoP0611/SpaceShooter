using UnityEngine;

public class BackgroundScrolling : MonoBehaviour
{
    public float scrollingSpeed;

    private Material backgroundMat;
    private float offsetValue = 0;

    private void Awake()
    {
        backgroundMat = GetComponent<SpriteRenderer>().material;
    }

    void Update()
    {
        offsetValue += Time.deltaTime * scrollingSpeed;
        backgroundMat.SetTextureOffset("_MainTex", new Vector2(0, offsetValue));
    }
}
