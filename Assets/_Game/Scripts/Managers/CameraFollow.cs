using UnityEngine;

[DisallowMultipleComponent]
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Vector3 offset = new Vector3(0f, 4.8f, -8.4f);
    [SerializeField] private float followSmooth = 8f;
    [SerializeField] private float lookHeight = 1.1f;

    private Transform target;

    private void LateUpdate()
    {
        if (target == null)
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                target = player.transform;
            }
        }

        if (target == null)
        {
            return;
        }

        Vector3 desired = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * followSmooth);

        Vector3 lookPos = target.position + new Vector3(0f, lookHeight, 5f);
        Quaternion targetRot = Quaternion.LookRotation(lookPos - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * followSmooth);
    }
}
