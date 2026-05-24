using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private float pulseSpeed = 4f;
    [SerializeField] private float pulseAmount = 0.07f;

    private Vector3 baseScale;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        baseScale = transform.localScale;
    }

    private void Update()
    {
        // פולס קל כדי לתת חיים למכשול
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = new Vector3(baseScale.x, baseScale.y * pulse, baseScale.z);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            GameManager.Instance?.TriggerGameOver("Obstacle Collision");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance?.TriggerGameOver("Obstacle Trigger");
        }
    }
}
