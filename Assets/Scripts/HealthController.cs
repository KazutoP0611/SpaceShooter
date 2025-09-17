using UnityEngine;
using UnityEngine.UI;

public class HealthController : MonoBehaviour
{
    [SerializeField] Image healthImg;
    [SerializeField] Sprite healthSprite;
    [SerializeField] Sprite borderSprite;

    Image[] healthSprites;

    public void Init(int health)
    {
        healthSprites = new Image[health];
        for (int i = 0; i < health; i++)
        {
            healthSprites[i] = Instantiate(healthImg, transform);
            healthSprites[i].sprite = healthSprite;
        }
    }

    public void LoseHealth(int healthIndex)
    {
        healthSprites[healthIndex].sprite = borderSprite;
    }

    public void AddHealth(int healthIndex)
    {
        healthSprites[healthIndex - 1].sprite = healthSprite;
    }
}
