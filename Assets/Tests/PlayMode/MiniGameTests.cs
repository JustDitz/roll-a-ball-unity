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
        yield return RestartFromResults();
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
        yield return RestartFromResults();
    }

    private static IEnumerator RestartFromResults()
    {
        Assert.That(Text("Help").text, Is.EqualTo("WASD / ARROWS"));
        var hint = Text("Restart Hint");
        Assert.That(hint.gameObject.activeInHierarchy, Is.True);
        Assert.That(hint.text, Is.EqualTo("Press R to restart"));
        var settings = InputSystem.settings;
        var background = settings.backgroundBehavior;
        var editorFocus = settings.editorInputBehaviorInPlayMode;
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        var keyboard = InputSystem.AddDevice<Keyboard>();
        try
        {
            keyboard.MakeCurrent();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.R));
            float deadline = Time.realtimeSinceStartup + 5f;
            while (hint != null && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(hint == null, Is.True, "Pressing R must reload the scene");
            yield return null;
            Assert.That(Text("CountText").text, Is.EqualTo("Count: 0 / 12"));
            Assert.That(Text("Restart Hint").gameObject.activeInHierarchy, Is.False);
            Assert.That(GameObject.Find("Player"), Is.Not.Null);
            Assert.That(GameObject.Find("Enemy"), Is.Not.Null);
            Assert.That(GameObject.Find("PickUp Parent").transform.Cast<Transform>().Count(t => t.gameObject.activeSelf), Is.EqualTo(12));
        }
        finally
        {
            InputSystem.RemoveDevice(keyboard);
            settings.backgroundBehavior = background;
            settings.editorInputBehaviorInPlayMode = editorFocus;
        }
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

    [UnityTest]
    public IEnumerator FourRoundedCornersBounceAnIncomingBall()
    {
        var corners = GameObject.Find("Bumpers");
        Assert.That(corners, Is.Not.Null, "The four curved bumpers are missing");
        Assert.That(corners.transform.childCount, Is.EqualTo(4));
        var north = GameObject.Find("North Wall").GetComponent<BoxCollider>().bounds;
        var east = GameObject.Find("East Wall").GetComponent<BoxCollider>().bounds;
        Assert.That(north.size.x, Is.EqualTo(12.7f).Within(.03f), "Straight side must reach both corner tangents");
        Assert.That(east.size.z, Is.EqualTo(12.7f).Within(.03f), "Straight side must reach both corner tangents");
        Assert.That(north.max.x, Is.EqualTo(corners.transform.Find("Bumper NE").position.x).Within(.03f));
        Assert.That(east.max.z, Is.EqualTo(corners.transform.Find("Bumper NE").position.z).Within(.03f));
        var body = GameObject.Find("Player").GetComponent<Rigidbody>();
        var inward = new Vector3(-1f, 0f, -1f).normalized;
        foreach (Transform corner in corners.transform)
        {
            Assert.That(corner.GetComponent<MeshCollider>().sharedMesh.vertexCount, Is.GreaterThan(32));
        }
        body.position = new Vector3(8.4f, .5f, 8.4f);
        body.linearVelocity = -inward * 7f;
        yield return new WaitForSeconds(.28f);
        Assert.That(Vector3.Dot(body.linearVelocity, inward), Is.GreaterThan(3f));
        Assert.That(body.position.y, Is.LessThan(1f));
    }

    [UnityTest]
    public IEnumerator PlayerCanTravelThroughEitherPortalWithoutBouncingBack()
    {
        var a = GameObject.Find("Portal A");
        var b = GameObject.Find("Portal B");
        Assert.That(a, Is.Not.Null, "Portal A is missing");
        Assert.That(b, Is.Not.Null, "Portal B is missing");
        var body = GameObject.Find("Player").GetComponent<Rigidbody>();
        body.position = a.transform.position + Vector3.up * .5f;
        yield return new WaitForSeconds(.15f);
        Assert.That(Vector3.Distance(body.position, b.transform.Find("Exit").position), Is.LessThan(.9f));
        yield return new WaitForSeconds(.65f);
        Assert.That(Vector3.Distance(body.position, b.transform.position), Is.LessThan(4f));
        body.position = b.transform.position + Vector3.up * .5f;
        body.linearVelocity = Vector3.zero;
        yield return new WaitForSeconds(.15f);
        Assert.That(Vector3.Distance(body.position, a.transform.Find("Exit").position), Is.LessThan(.9f));
    }

    [UnityTest]
    public IEnumerator EnemyCanWarpAndKeepChasingOnTheNavMesh()
    {
        var a = GameObject.Find("Portal A");
        var b = GameObject.Find("Portal B");
        Assert.That(a, Is.Not.Null);
        Assert.That(b, Is.Not.Null);
        var agent = GameObject.Find("Enemy").GetComponent<NavMeshAgent>();
        Assert.That(agent.Warp(a.transform.position), Is.True);
        yield return new WaitForSeconds(.22f);
        var started = agent.transform.position;
        Assert.That(Vector3.Distance(started, b.transform.Find("Exit").position), Is.LessThan(1.1f));
        Assert.That(agent.isOnNavMesh, Is.True);
        yield return new WaitForSeconds(.45f);
        Assert.That(Vector3.Distance(agent.transform.position, started), Is.GreaterThan(.25f));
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
