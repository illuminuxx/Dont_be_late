using UnityEngine;

public class LoopTrigger : MonoBehaviour
{
    public enum TriggerType { Forward, Backward, FinalWin }
    public TriggerType type;
    public GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (type == TriggerType.Forward)
                gameManager.OnPlayerChooseForward();
            else if (type == TriggerType.Backward)
                gameManager.OnPlayerChooseBackward();
            else if (type == TriggerType.FinalWin)
                gameManager.TriggerWin();
        }
    }
}
