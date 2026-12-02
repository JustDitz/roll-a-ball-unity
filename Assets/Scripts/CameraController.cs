using UnityEngine;

public sealed class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    private Vector3 offset;

    private void Start() => offset = transform.position - player.position;

    private void LateUpdate()
    {
        // If the enemy catches the player, keep the last camera view.
        if (player != null) transform.position = player.position + offset;
    }
}
