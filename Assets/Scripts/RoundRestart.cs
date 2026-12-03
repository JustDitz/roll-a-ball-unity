using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Lives on the result panel, which is only active after a win or loss.
public sealed class RoundRestart : MonoBehaviour
{
    private void Update()
    {
        if (Keyboard.current?.rKey.wasPressedThisFrame == true)
            SceneManager.LoadScene(gameObject.scene.buildIndex);
    }
}
