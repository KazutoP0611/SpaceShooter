using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelController : MonoBehaviour
{
    [Header("Gameover Panel Settings")]
    [SerializeField] Animator gameOverPanelAnimator;
    [SerializeField] string gameOverFadeInString;

    [SerializeField] Image bgImage;
    [SerializeField] Color gameOverBGColor;
    [SerializeField] Color gameClearBGColor;

    [SerializeField] TextMeshProUGUI gameOverText;
    [SerializeField] string gameOverString;
    [SerializeField] string gameClearString;

    public void TriggerGameOverPanel(bool clear)
    {
        bgImage.color = clear ? gameClearBGColor : gameOverBGColor;
        gameOverText.text = clear ? gameClearString : gameOverString;

        gameOverPanelAnimator.SetTrigger(gameOverFadeInString);
    }
}
