using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class MiniGameTests
{
    [UnitySetUp]
    public IEnumerator OpenArena()
    {
        yield return SceneManager.LoadSceneAsync("MiniGame");
        yield return null;
    }

    [UnityTest]
    public IEnumerator KeyboardMovesBallAndCameraKeepsOffset()
    {
        var settings = InputSystem.settings;
        var background = settings.backgroundBehavior;
        var editorFocus = settings.editorInputBehaviorInPlayMode;
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        var keyboard = InputSystem.AddDevice<Keyboard>();
        var mouse = InputSystem.AddDevice<Mouse>();
        try
        {
            // Batch mode may start with no OS input devices. Register the test devices
            // before PlayerInput enables, so it can create its InputUser on scene load.
            yield return SceneManager.LoadSceneAsync("MiniGame");
            yield return null;
            var player = GameObject.Find("Player");
            var camera = Camera.main.transform;
            var start = player.transform.position;
            var offset = camera.position - start;
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Keyboard&Mouse", keyboard, mouse);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
            yield return new WaitForSeconds(.48f);
            Assert.That(player.transform.position.x, Is.GreaterThan(start.x + .35f));
            Assert.That((camera.position - player.transform.position - offset).magnitude, Is.LessThan(.15f));
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;
        }
        finally
        {
            InputSystem.RemoveDevice(keyboard);
            InputSystem.RemoveDevice(mouse);
            settings.backgroundBehavior = background;
            settings.editorInputBehaviorInPlayMode = editorFocus;
        }
    }

    [UnityTest]
    public IEnumerator PickupRotatesAndPhysicalTriggerUpdatesScoreOnce()
    {
        var pickup = GameObject.Find("PickUp Parent").transform.GetChild(0);
        var rotation = pickup.rotation;
        yield return new WaitForSeconds(.15f);
        Assert.That(Quaternion.Angle(rotation, pickup.rotation), Is.GreaterThan(2f));
        yield return Collect(pickup);
        Assert.That(pickup.gameObject.activeSelf, Is.False);
        Assert.That(Text("CountText").text, Is.EqualTo("Count: 1 / 12"));
    }

    [UnityTest]
    public IEnumerator AllPickupsWinAndStopTheClock()
    {
        var pickups = GameObject.Find("PickUp Parent").transform.Cast<Transform>().ToArray();
        Assert.That(pickups.Length, Is.EqualTo(12));
        Assert.That(Text("TimeText").text, Is.EqualTo("Time: 00:00.0").Or.StartWith("Time: 00:00."));
        foreach (var pickup in pickups) yield return Collect(pickup);
        yield return null;
        Assert.That(Text("CountText").text, Is.EqualTo("Count: 12 / 12"));
        Assert.That(Text("WinText").gameObject.activeInHierarchy, Is.True);
        Assert.That(Text("WinText").text, Is.EqualTo("You Win!"));
        Assert.That(GameObject.Find("Enemy"), Is.Null);
        var stopped = Text("TimeText").text;
        Assert.That(stopped, Is.Not.EqualTo("Time: 00:00.0"));
        yield return new WaitForSeconds(.4f);
        Assert.That(Text("TimeText").text, Is.EqualTo(stopped));
    }

    [UnityTest]
    public IEnumerator EnemyNavigatesToIdlePlayerThenLossStopsTheClock()
    {
        var agent = GameObject.Find("Enemy").GetComponent<NavMeshAgent>();
        var start = agent.transform.position;
        yield return new WaitForSeconds(.8f);
        Assert.That(agent.isOnNavMesh, Is.True);
        Assert.That(Vector3.Distance(agent.transform.position, start), Is.GreaterThan(.25f));
        float deadline = Time.unscaledTime + 12f;
        while (GameObject.Find("Player") != null && Time.unscaledTime < deadline) yield return null;
        Assert.That(GameObject.Find("Player"), Is.Null, "The chasing enemy should catch the idle player");
        Assert.That(Text("WinText").text, Is.EqualTo("You Lose!"));
        var stopped = Text("TimeText").text;
        yield return new WaitForSeconds(.4f);
        Assert.That(Text("TimeText").text, Is.EqualTo(stopped));
        LogAssert.NoUnexpectedReceived();
    }

    [UnityTest]
    public IEnumerator BakedNavigationAndPushableObstaclesArePresent()
    {
        var ground = GameObject.Find("Ground");
        Assert.That(ground.GetComponent<NavMeshSurface>().navMeshData, Is.Not.Null);
        Assert.That(NavMesh.CalculateTriangulation().indices.Length, Is.GreaterThan(3));
        Assert.That(ground.transform.Find("Static Obstacles/Ramp"), Is.Not.Null);
        Assert.That(GameObject.Find("Walls").transform.childCount, Is.EqualTo(4));
        var box = GameObject.Find("Dynamic Obstacles").transform.GetChild(0);
        var obstacle = box.GetComponent<NavMeshObstacle>();
        var body = box.GetComponent<Rigidbody>();
        Assert.That(obstacle.carving, Is.True);
        Assert.That(body.mass, Is.EqualTo(.1f).Within(.01f));
        var start = box.position;
        body.AddForce(Vector3.right * 2f, ForceMode.VelocityChange);
        yield return new WaitForSeconds(.25f);
        Assert.That(box.position.x, Is.GreaterThan(start.x + .08f));
    }

    private static IEnumerator Collect(Transform pickup)
    {
        var body = GameObject.Find("Player").GetComponent<Rigidbody>();
        body.linearVelocity = Vector3.zero;
        body.position = pickup.position;
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
    }

    private static TMP_Text Text(string name) => Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single(t => t.name == name);
}
