using UnityEngine;

public class Coin : MonoBehaviour
{
    private bool collected;

    // איסוף מטבע כאשר שחקן נכנס ל-Trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || other == null)
        {
            return;
        }

        if (other.GetComponent<PlayerController>() == null)
        {
            return;
        }

        collected = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(1);
        }

        // המטבע נעלם לאחר איסוף
        gameObject.SetActive(false);
    }
}
