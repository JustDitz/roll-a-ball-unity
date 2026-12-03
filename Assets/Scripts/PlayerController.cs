using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public sealed class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private Transform pickups;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private TMP_Text endText;
    [SerializeField] private GameObject enemy;
    [SerializeField] private RoundStopwatch stopwatch;

    private Rigidbody body;
    private Vector2 movement;
    private int count;
    private int total;
    private bool finished;
    public bool RoundActive => !finished;

    private void Awake() => body = GetComponent<Rigidbody>();

    private void Start()
    {
        total = pickups.childCount;
        endText.gameObject.SetActive(false);
        UpdateScore();
    }

    private void OnMove(InputValue input) => movement = input.Get<Vector2>();

    private void FixedUpdate()
    {
        if (!finished)
            body.AddForce(new Vector3(movement.x, 0f, movement.y) * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (finished || !other.CompareTag("PickUp") || !other.gameObject.activeSelf) return;
        other.gameObject.SetActive(false);
        count++;
        UpdateScore();
        if (count == total)
        {
            EndRound("You Win!");
            if (enemy != null) Destroy(enemy);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (finished || !collision.gameObject.CompareTag("Enemy")) return;
        EndRound("You Lose!");
        Destroy(gameObject);
    }

    private void UpdateScore() => countText.text = $"Count: {count} / {total}";

    private void EndRound(string message)
    {
        finished = true;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        stopwatch.StopTimer();
        endText.text = message;
        endText.gameObject.SetActive(true);
        if (endText.transform.parent != null) endText.transform.parent.gameObject.SetActive(true);
    }
}
