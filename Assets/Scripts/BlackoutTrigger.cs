using UnityEngine;
using System.Collections;


public class CorridorBlackoutTrigger : MonoBehaviour
{
    [Header("Источники света")]
    [Tooltip("Весь обычный свет в коридоре (выключится при входе в триггер)")]
    public GameObject normalLightsGroup;

    [Tooltip("Ваш аварийный свет (включится при входе в триггер)")]
    public GameObject emergencyLightsGroup;

    [Header("Модельки и материалы аварийных ламп")]
    [Tooltip("Модельки ламп (всегда висят в сцене)")]
    public MeshRenderer[] emergencyLampModels;

    [Tooltip("Обычный (темный) материал ламп")]
    public Material offMaterial;

    [Tooltip("Ваш светящийся аварийный материал")]
    public Material onMaterial;

    [Header("Звук отключения света")]
    [Tooltip("Источник звука со сцены (например, звук рубильника или выключения ламп)")]
    public AudioSource blackoutAudioSource;
    
    [Tooltip("Необязательно: если в AudioSource не выбран клип, можно закинуть звук прямо сюда")]
    public AudioClip blackoutClip;

    private bool isTriggered = false;

    private void OnEnable()
    {
        isTriggered = false;
        SetEmergencyMode(false);
    }

    private void OnDisable()
    {
        isTriggered = false;
        SetEmergencyMode(false);
    }

    private void OnTriggerEnter(Collider other)
{
    if (!isTriggered && other.CompareTag("Player"))
    {
        isTriggered = true;
        StartCoroutine(BlackoutSequence()); // Запускаем корутину
    }
}

private IEnumerator BlackoutSequence()
{
    PlayBlackoutSound();
    yield return new WaitForSeconds(0.5f); // Задержка 2 секунды
    SetEmergencyMode(true);
}

    private void SetEmergencyMode(bool isEmergency)
    {
        if (normalLightsGroup != null)
            normalLightsGroup.SetActive(!isEmergency);

        if (emergencyLightsGroup != null)
            emergencyLightsGroup.SetActive(isEmergency);

        Material targetMat = isEmergency ? onMaterial : offMaterial;
        if (targetMat != null)
        {
            foreach (MeshRenderer lamp in emergencyLampModels)
            {
                if (lamp != null)
                    lamp.material = targetMat;
            }
        }
    }

    private void PlayBlackoutSound()
    {
        if (blackoutAudioSource == null) return;

        if (blackoutClip != null)
            blackoutAudioSource.PlayOneShot(blackoutClip);
        else
            blackoutAudioSource.Play();
    }
}