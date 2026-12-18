using UnityEngine;

public class PortraitEyesFollow : MonoBehaviour
{
    public Transform playerCamera;
    public Transform portraitPlane; // Сюда перетащи сам Quad/холст портрета, который повернут лицом в коридор!
    public Transform leftPupil;
    public Transform rightPupil;
    public float maxHorizontalOffset = 0.04f; // Широкий ход влево-вправо
    public float maxVerticalOffset = 0.008f;  // Минимальный ход вверх-вниз (в 5 раз меньше!)


    private Vector3 leftStartLocalPos;
    private Vector3 rightStartLocalPos;

    void Start()
    {
        if (leftPupil != null) leftStartLocalPos = leftPupil.localPosition;
        if (rightPupil != null) rightStartLocalPos = rightPupil.localPosition;
    }

    void Update()
    {
        if (playerCamera == null || portraitPlane == null) return;

        // Направление от центра портрета к камере игрока в мировых координатах
        Vector3 toPlayer = (playerCamera.position - portraitPlane.position).normalized;

        // Проецируем это направление на "право" и "верх" самого холста
        float horizontal = Vector3.Dot(toPlayer, portraitPlane.right);
        float vertical = Vector3.Dot(toPlayer, portraitPlane.up);

        // Смещаем зрачки в локальных координатах родителя зрачков
                Vector3 offset = new Vector3(
            Mathf.Clamp(horizontal * maxHorizontalOffset, -maxHorizontalOffset, maxHorizontalOffset),
            Mathf.Clamp(vertical * maxVerticalOffset, -maxVerticalOffset, maxVerticalOffset),
            0f
        );


        if (leftPupil != null) leftPupil.localPosition = leftStartLocalPos + offset;
        if (rightPupil != null) rightPupil.localPosition = rightStartLocalPos + offset;
    }
}
