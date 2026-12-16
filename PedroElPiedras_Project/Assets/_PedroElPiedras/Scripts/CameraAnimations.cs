using JetBrains.Annotations;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CameraAnimations : MonoBehaviour
{
    public CinemachineCamera cmCamera;

    public CinemachineBasicMultiChannelPerlin noise;
    private Coroutine shakeCoroutine;
    public CinemachineHardLookAt hardLookAt;

    float originalFOV;
    private Vector3 originalLookOffset;

    private void Awake()
    {
        if (noise == null) return;
        noise.AmplitudeGain = 0f;
        originalLookOffset = hardLookAt.LookAtOffset;

        
    }
    void Start()
    {
        originalFOV = cmCamera.Lens.FieldOfView;
    }

    public IEnumerator Zoom(float targetFOV, float duration)
    {
        float startFOV = cmCamera.Lens.FieldOfView;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);

            cmCamera.Lens.FieldOfView = Mathf.Lerp(startFOV, targetFOV, t);

            yield return null;
        }

        cmCamera.Lens.FieldOfView = targetFOV;
    }

    public IEnumerator ResetCamera()
    {
        yield return StartCoroutine(Zoom(originalFOV, 1f));
    }

    public void Shake(float intensity, float duration)
    {
        if (noise == null || noise.NoiseProfile == null) return;
        if (shakeCoroutine != null) StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(CameraShake(intensity, duration));
    }

    IEnumerator CameraShake(float intensity, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float strength = Mathf.Lerp(intensity, 0f, elapsed / duration);

            noise.AmplitudeGain = strength;

            yield return null;
        }

        noise.AmplitudeGain = 0f;
        shakeCoroutine = null;
    }

    public IEnumerator CameraOffset(Vector3 targetOffset, float duration)
    {
        Vector3 startOffset = hardLookAt.LookAtOffset;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);

            hardLookAt.LookAtOffset = Vector3.Lerp(startOffset, targetOffset, t);

            yield return null;
        }

        hardLookAt.LookAtOffset = targetOffset;
    }

    public Vector3 GetOriginalOffset()
    {
        return originalLookOffset;
    }
}
