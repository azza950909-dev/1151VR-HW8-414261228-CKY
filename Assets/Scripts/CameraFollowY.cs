using UnityEngine;

public class CameraFollowY : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float yOffset = 0f;
    [SerializeField] private bool onlyMoveUp = true;

    private float highestY;

    private void Start()
    {
        if (target != null) highestY = transform.position.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        float desiredY = target.position.y + yOffset;
        float newY = onlyMoveUp ? Mathf.Max(highestY, desiredY) : desiredY;
        highestY = newY;

        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
