using UnityEngine;

[DisallowMultipleComponent]
public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;
    [SerializeField] private ParticleSystem collectFxPrefab;

    private bool collected;

    private void Reset()
    {
        gameObject.tag = "Coin";
    }

    public void Collect(PlayerController collector)
    {
        if (collected)
        {
            return;
        }

        collected = true;

        GameManager.Instance?.AddCoin(coinValue);
        AudioManager.Instance?.PlayCoin();

        SpawnCollectFx();
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        collected = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == null)
        {
            return;
        }

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            Collect(player);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null)
        {
            return;
        }

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            Collect(player);
        }
    }

    private void SpawnCollectFx()
    {
        if (collectFxPrefab != null)
        {
            ParticleSystem fx = Instantiate(collectFxPrefab, transform.position, Quaternion.identity);
            fx.Play();
            Destroy(fx.gameObject, 1.2f);
            return;
        }

        // fallback: אפקט חלקיקים פשוט שנוצר בריצה
        GameObject fxGo = new GameObject("CoinCollectFx");
        fxGo.transform.position = transform.position;
        ParticleSystem ps = fxGo.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration = 0.35f;
        main.startLifetime = 0.35f;
        main.startSpeed = 2.4f;
        main.startSize = 0.12f;
        main.startColor = new Color(1f, 0.92f, 0.2f, 1f);
        main.maxParticles = 30;

        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 18) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.2f;

        ps.Play();
        Destroy(fxGo, 1.2f);
    }
}
