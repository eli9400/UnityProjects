using UnityEngine;

[DisallowMultipleComponent]
public class CameraShake : MonoBehaviour
{
    private static CameraShake instance;

    private float shakeDuration;
    private float shakeMagnitude;
    private Vector3 basePosition;

    private void Awake()
    {
        instance = this;
        basePosition = transform.localPosition;
    }

    private void LateUpdate()
    {
        if (shakeDuration <= 0f)
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, basePosition, Time.deltaTime * 12f);
            return;
        }

        shakeDuration -= Time.unscaledDeltaTime;
        Vector3 random = Random.insideUnitSphere * shakeMagnitude;
        random.z = 0f;
        transform.localPosition = basePosition + random;
    }

    public static void ShakeOnce(float duration, float magnitude)
    {
        if (instance == null)
        {
            return;
        }

        instance.shakeDuration = Mathf.Max(instance.shakeDuration, duration);
        instance.shakeMagnitude = Mathf.Max(instance.shakeMagnitude, magnitude);
    }
}
