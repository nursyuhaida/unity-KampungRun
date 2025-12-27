using UnityEngine;

public class ChickenChaser : MonoBehaviour
{
    public Transform player;
    public float speed = 6f;
    public float followDistance = 3f;

    void Update()
    {
        if (player == null) return;

        Vector3 targetPos = player.position - player.forward * followDistance;
        targetPos.y = transform.position.y;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
        transform.LookAt(player);

        if (player == null)
{
    Debug.LogWarning("ChickenChaser: Player is not assigned!");
    return;
}

    }
}
