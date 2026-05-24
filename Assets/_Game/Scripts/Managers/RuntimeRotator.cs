using UnityEngine;

public class RuntimeRotator : MonoBehaviour
{
    [SerializeField] private Vector3 axis = new Vector3(0f, 80f, 0f);

    private void Update()
    {
        transform.Rotate(axis * Time.deltaTime, Space.Self);
    }
}
