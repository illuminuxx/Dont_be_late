using UnityEngine;

public class LoopTrigger : MonoBehaviour
{
    public enum TriggerType { Forward, Backward, FinalWin }
    public TriggerType type;
    public GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (type == TriggerType.Forward)
        {
            gameManager.OnPlayerChooseForward();
        }
        else if (type == TriggerType.Backward)
        {
            gameManager.OnPlayerChooseBackward();
        }
        else if (type == TriggerType.FinalWin)
        {
            // Страховка: срабатывает только если наступила 5-я минута (10:05)
            if (gameManager != null && gameManager.currentMinute >= 5)
            {
                gameManager.TriggerWin();
            }
        }
    }
}
