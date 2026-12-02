using TMPro;
using UnityEngine;

public sealed class RoundStopwatch : MonoBehaviour
{
    [SerializeField] private TMP_Text clockText;
    private float startedAt;
    private bool stopped;

    private void Start()
    {
        startedAt = Time.time;
        Draw(0f);
    }

    private void Update()
    {
        if (!stopped) Draw(Time.time - startedAt);
    }

    public void StopTimer()
    {
        if (stopped) return;
        Draw(Time.time - startedAt);
        stopped = true;
    }

    private void Draw(float seconds)
    {
        int tenths = Mathf.FloorToInt(seconds * 10f);
        clockText.text = $"Time: {tenths / 600:00}:{tenths / 10 % 60:00}.{tenths % 10}";
    }
}
