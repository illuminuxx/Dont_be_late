using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [System.Serializable]
    public class AnomalyEntry
    {
        public string name; // Название для удобства в инспекторе
        public GameObject anomalyObject; // Объект аномалии (включится)
        public List<GameObject> objectsToHide; // Обычные объекты, которые нужно скрыть на время этой аномалии
    }

    [Header("Настройки времени")]
    public int currentMinute = 0; // От 0 (10:00) до 5 (10:05)
    public TextMeshProUGUI phoneClockText;

    [Header("Аномалии")]
    [Range(0f, 1f)]
    public float anomalyChance = 0.65f; // Шанс появления аномалии (65%)
    public int forceAnomalyIndex = -1; // -1 = обычный рандом, 0 и выше = принудительно включить конкретную аномалию по номеру
    public List<AnomalyEntry> anomalies;

    private bool hasAnomaly = false;
    private int lastAnomalyIndex = -1;
    private List<int> remainingBag = new List<int>(); // "Мешок" рандома, чтобы все аномалии успели выпасть без частых повторов

    [Header("Телепортация и Финал")]
    public CharacterController playerController;
    public Transform spawnPointForward;
    public Transform spawnPointBackward;
    public GameObject finalAuditoriumDoor;
    [Tooltip("Опционально: глухая стена на месте финальной двери, которая скроется на 10:05")]
    public GameObject normalWallInsteadOfDoor;
    public GameObject winScreenUI;

    private float cooldownTimer = 0f;

    void Start()
    {
        RefillBag();
        ResetAllToNormal();
        UpdateClockUI();
        UpdateFinalDoorState();

        if (currentMinute >= 5)
        {
            hasAnomaly = false;
        }
        else
        {
            GenerateLoop(forceAnomalyIndex >= 0); // Если задан индекс теста — спавним сразу!
        }
    }

    void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;
    }

    public void OnPlayerChooseForward()
    {
        if (cooldownTimer > 0f || currentMinute >= 5) return;
        cooldownTimer = 0.5f;

        if (!hasAnomaly)
            currentMinute++;
        else
            currentMinute = 0;

        TeleportPlayer(spawnPointForward);
        ProcessNextLoop();
    }

    public void OnPlayerChooseBackward()
    {
        if (cooldownTimer > 0f || currentMinute >= 5) return;
        cooldownTimer = 0.5f;

        Transform target = spawnPointBackward != null ? spawnPointBackward : spawnPointForward;

        if (hasAnomaly)
            currentMinute++;
        else
            currentMinute = 0;

        TeleportPlayer(target);
        ProcessNextLoop();
    }

    void ProcessNextLoop()
    {
        UpdateClockUI();
        UpdateFinalDoorState();

        if (currentMinute >= 5)
        {
            ResetAllToNormal();
            hasAnomaly = false;
        }
        else
        {
            bool spawnAnomaly = forceAnomalyIndex >= 0 ? true : (Random.value < anomalyChance);
            GenerateLoop(spawnAnomaly);
        }
    }

    void UpdateFinalDoorState()
    {
        bool isFinalMinute = currentMinute >= 5;

        if (finalAuditoriumDoor != null)
            finalAuditoriumDoor.SetActive(isFinalMinute);

        if (normalWallInsteadOfDoor != null)
            normalWallInsteadOfDoor.SetActive(!isFinalMinute);
    }

    void GenerateLoop(bool spawnAnomaly)
    {
        ResetAllToNormal();
        hasAnomaly = spawnAnomaly;

        if (hasAnomaly && anomalies.Count > 0)
        {
            int chosenIndex;
            if (forceAnomalyIndex >= 0 && forceAnomalyIndex < anomalies.Count)
            {
                chosenIndex = forceAnomalyIndex;
            }
            else
            {
                if (remainingBag.Count == 0) RefillBag();

                int bagIndex = Random.Range(0, remainingBag.Count);
                chosenIndex = remainingBag[bagIndex];

                if (anomalies.Count > 1 && chosenIndex == lastAnomalyIndex)
                {
                    bagIndex = (bagIndex + 1) % remainingBag.Count;
                    chosenIndex = remainingBag[bagIndex];
                }

                remainingBag.RemoveAt(bagIndex);
            }

            lastAnomalyIndex = chosenIndex;

            AnomalyEntry entry = anomalies[chosenIndex];
            if (entry.anomalyObject != null)
                entry.anomalyObject.SetActive(true);

            foreach (var obj in entry.objectsToHide)
            {
                if (obj != null) obj.SetActive(false);
            }

            Debug.Log("Выпала аномалия: " + entry.name);
        }
        else
        {
            Debug.Log("Коридор чистый");
        }
    }

    void RefillBag()
    {
        remainingBag.Clear();
        for (int i = 0; i < anomalies.Count; i++)
            remainingBag.Add(i);
    }

    void ResetAllToNormal()
    {
        foreach (var entry in anomalies)
        {
            if (entry.anomalyObject != null)
                entry.anomalyObject.SetActive(false);

            foreach (var obj in entry.objectsToHide)
            {
                if (obj != null) obj.SetActive(true);
            }
        }
    }

    void TeleportPlayer(Transform targetPoint)
    {
        playerController.enabled = false;
        playerController.transform.position = targetPoint.position;
        playerController.transform.rotation = targetPoint.rotation;
        playerController.enabled = true;

        var movement = playerController.GetComponent<PlayerMovement>();
        if (movement != null) movement.ResetLook();
    }

    void UpdateClockUI()
    {
        if (phoneClockText != null)
            phoneClockText.text = $"10:0{currentMinute}";
    }

    public void TriggerWin()
    {
        if (currentMinute < 5) return; // Страховка: победа только на 10:05

        if (winScreenUI != null)
            winScreenUI.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
