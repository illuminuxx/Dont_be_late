using UnityEngine;

public class PhoneUIController : MonoBehaviour
{
    public GameObject introPhonePanel;
    public GameObject hudPhonePanel;
    public PlayerMovement playerMovement;

    void Start()
    {
        introPhonePanel.SetActive(true);
        hudPhonePanel.SetActive(false);
        playerMovement.canMove = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnReplyButtonClicked()
    {
        introPhonePanel.SetActive(false);
        playerMovement.canMove = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!playerMovement.canMove) return;

        if (Input.GetKey(KeyCode.Tab) || Input.GetMouseButton(1))
            hudPhonePanel.SetActive(true);
        else
            hudPhonePanel.SetActive(false);
    }
}
