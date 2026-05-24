using UnityEngine;

public static class SceneBootstrapper
{
    public static void EnsureBaseScene()
    {
        EnsureMainCamera();
        EnsurePlayer();
        EnsureGround();
        EnsureLighting();
        EnsureBackdrop();
        CleanupLegacy2DCoins();
    }

    private static void EnsureMainCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camGo = new GameObject("Main Camera");
            cam = camGo.AddComponent<Camera>();
            cam.tag = "MainCamera";
            camGo.AddComponent<AudioListener>();
        }

        cam.orthographic = false;
        cam.fieldOfView = 60f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.37f, 0.76f, 1f);

        if (cam.GetComponent<CameraFollow>() == null)
        {
            cam.gameObject.AddComponent<CameraFollow>();
        }

        if (cam.GetComponent<CameraShake>() == null)
        {
            cam.gameObject.AddComponent<CameraShake>();
        }
    }

    private static void EnsurePlayer()
    {
        GameObject player = GameObject.Find("Player");
        if (player == null)
        {
            player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 1f, 0f);
        }

        if (player.GetComponent<PlayerController>() == null)
        {
            player.AddComponent<PlayerController>();
        }

        if (player.GetComponent<Rigidbody>() == null)
        {
            Rigidbody rb = player.AddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }

        if (player.GetComponent<CapsuleCollider>() == null)
        {
            CapsuleCollider col = player.AddComponent<CapsuleCollider>();
            col.height = 1.8f;
            col.radius = 0.4f;
            col.center = new Vector3(0f, 0.9f, 0f);
        }

        // אם Tag "Player" לא קיים בפרויקט, נשמור בלי לשבור
        TrySetTag(player, "Player");
    }

    private static void EnsureGround()
    {
        GameObject ground = GameObject.Find("Ground");
        if (ground == null)
        {
            ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
        }

        ground.transform.position = new Vector3(0f, -0.5f, 22f);
        ground.transform.localScale = new Vector3(12f, 1f, 120f);

        Renderer renderer = ground.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            renderer.material.color = new Color(0.17f, 0.2f, 0.26f);
        }

        if (ground.GetComponent<BoxCollider>() == null)
        {
            ground.AddComponent<BoxCollider>();
        }

        BoxCollider2D col2D = ground.GetComponent<BoxCollider2D>();
        if (col2D != null)
        {
            col2D.enabled = false;
        }

        TrySetTag(ground, "Ground");
    }

    private static void EnsureLighting()
    {
        Light light = Object.FindFirstObjectByType<Light>();
        if (light == null)
        {
            GameObject lightGo = new GameObject("Directional Light");
            light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
        }

        light.intensity = 1.45f;
        light.color = new Color(1f, 0.97f, 0.88f);
        light.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.7f, 0.82f, 1f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.6f, 0.82f, 1f);
        RenderSettings.fogDensity = 0.012f;
    }

    private static void EnsureBackdrop()
    {
        GameObject backdrop = GameObject.Find("RunnerBackdrop");
        if (backdrop != null)
        {
            return;
        }

        backdrop = GameObject.CreatePrimitive(PrimitiveType.Cube);
        backdrop.name = "RunnerBackdrop";
        backdrop.transform.position = new Vector3(0f, 8f, 65f);
        backdrop.transform.localScale = new Vector3(80f, 16f, 2f);

        Renderer r = backdrop.GetComponent<Renderer>();
        r.material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        r.material.color = new Color(0.55f, 0.85f, 1f);

        Collider c = backdrop.GetComponent<Collider>();
        if (c != null)
        {
            c.enabled = false;
        }
    }

    private static void TrySetTag(GameObject go, string tag)
    {
        try
        {
            go.tag = tag;
        }
        catch
        {
            // אם הטאג לא הוגדר בפרויקט, לא שוברים ריצה
        }
    }

    private static void CleanupLegacy2DCoins()
    {
        Coin[] coins = Object.FindObjectsByType<Coin>(FindObjectsSortMode.None);
        for (int i = 0; i < coins.Length; i++)
        {
            if (coins[i] == null)
            {
                continue;
            }

            bool has3DCollider = coins[i].GetComponent<Collider>() != null;
            bool has2DCollider = coins[i].GetComponent<Collider2D>() != null;
            if (has2DCollider && !has3DCollider)
            {
                coins[i].gameObject.SetActive(false);
            }
        }
    }
}
