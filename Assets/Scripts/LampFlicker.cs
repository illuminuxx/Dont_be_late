using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class LampFlicker : MonoBehaviour
{
    Light lamp;
    float baseIntensity;

    void Awake()
    {
        lamp = GetComponent<Light>();
        baseIntensity = lamp.intensity;
    }

    void OnEnable() => StartCoroutine(Flicker());

    IEnumerator Flicker()
    {
        while (true)
        {
            lamp.intensity = baseIntensity;
            yield return new WaitForSeconds(Random.Range(2f, 6f));

            for (int i = 0; i < Random.Range(2, 6); i++)
            {
                lamp.intensity = baseIntensity * 0.15f;
                yield return new WaitForSeconds(0.06f);
                lamp.intensity = baseIntensity;
                yield return new WaitForSeconds(0.09f);
            }
        }
    }
}