using UnityEngine;
using System.Collections;

public class CorridorBlackoutTrigger : MonoBehaviour
{
    [Header("Источники света")]
    [Tooltip("Весь обычный свет в коридоре (выключится при входе в триггер)")]
    public GameObject normalLightsGroup;

    [Tooltip("Ваш аварийный свет (включится при входе в триггер)")]
    public GameObject emergencyLightsGroup;

    [Header("Обычные потолочные лампы (для гашения Emission)")]
    [Tooltip("Материал светящихся потолочных ламп")]
    public Material normalLampMaterial;
    private Color originalNormalLampEmission;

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
    private LightmapData[] savedLightmaps;
    private bool isInitialized = false;

    private void Awake()
    {
        // Запоминаем запечённый свет и исходный цвет эмиссии потолочных ламп один раз при запуске
        savedLightmaps = LightmapSettings.lightmaps;

        if (normalLampMaterial != null && normalLampMaterial.HasProperty("_EmissionColor"))
        {
            originalNormalLampEmission = normalLampMaterial.GetColor("_EmissionColor");
        }

        isInitialized = true;
    }

    private void OnEnable()
    {
        isTriggered = false;
        if (isInitialized)
            SetEmergencyMode(false);
    }

    private void OnDisable()
    {
        isTriggered = false;
        if (isInitialized)
            SetEmergencyMode(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isTriggered && other.CompareTag("Player"))
        {
            isTriggered = true;
            StartCoroutine(BlackoutSequence());
        }
    }

    private IEnumerator BlackoutSequence()
    {
        PlayBlackoutSound();
        yield return new WaitForSeconds(0.5f);
        SetEmergencyMode(true);
    }

    private void SetEmergencyMode(bool isEmergency)
    {
        // 1. Выключаем/включаем реалтайм-лампы (если остались)
        if (normalLightsGroup != null)
            normalLightsGroup.SetActive(!isEmergency);

        // 2. Выключаем/включаем запечённый свет на стенах, полу и потолке
        if (savedLightmaps != null && savedLightmaps.Length > 0)
        {
            LightmapSettings.lightmaps = isEmergency ? new LightmapData[0] : savedLightmaps;
        }

        // 3. Гасим или возвращаем свечение (Emission) у плафонов потолочных ламп
        if (normalLampMaterial != null && normalLampMaterial.HasProperty("_EmissionColor"))
        {
            normalLampMaterial.SetColor("_EmissionColor", isEmergency ? Color.black : originalNormalLampEmission);
        }

        // 4. Включаем/выключаем аварийный свет
        if (emergencyLightsGroup != null)
            emergencyLightsGroup.SetActive(isEmergency);

        // 5. Меняем материал на модельках аварийных ламп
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
