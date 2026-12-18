#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEngine.XR;

public static class BuildSetup
{
    [MenuItem("Gorrila Run/Generate Starter Arena")]
    public static void GenerateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("PlayerRoot");
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(root.transform, false);
        cameraObject.transform.localPosition = new Vector3(0, 1.6f, 0);
        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();
        var headPose = cameraObject.AddComponent<TrackedPose>();
        headPose.node = XRNode.Head;
        headPose.rigRoot = root.transform;

        Transform left = CreateHand(root.transform, "LeftHand", XRNode.LeftHand);
        Transform right = CreateHand(root.transform, "RightHand", XRNode.RightHand);
        var locomotion = root.AddComponent<GorrilaRunPlayer>();
        locomotion.head = cameraObject.transform;
        locomotion.leftHand = left;
        locomotion.rightHand = right;

        CreateBlock("Arena Floor", new Vector3(0, -0.25f, 0), new Vector3(30, 0.5f, 30), new Color(0.18f, 0.55f, 0.32f));
        CreateBlock("Platform A", new Vector3(0, 1.2f, 4), new Vector3(3, 0.4f, 3), new Color(0.2f, 0.55f, 0.9f));
        CreateBlock("Platform B", new Vector3(-3, 2.2f, 7), new Vector3(2.5f, 0.4f, 2.5f), new Color(0.95f, 0.55f, 0.15f));
        CreateBlock("Platform C", new Vector3(3, 3.2f, 9), new Vector3(2.5f, 0.4f, 2.5f), new Color(0.75f, 0.25f, 0.35f));
        CreateBlock("Practice Wall", new Vector3(0, 2.5f, 13), new Vector3(10, 5, 0.5f), new Color(0.45f, 0.4f, 0.65f));

        var light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);
        light.intensity = 1.2f;

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
    }

    static Transform CreateHand(Transform root, string name, XRNode node)
    {
        var hand = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hand.name = name;
        hand.transform.SetParent(root, false);
        hand.transform.localScale = Vector3.one * 0.16f;
        Object.DestroyImmediate(hand.GetComponent<SphereCollider>());
        var pose = hand.AddComponent<TrackedPose>();
        pose.node = node;
        pose.rigRoot = root;
        return hand.transform;
    }

    static void CreateBlock(string name, Vector3 position, Vector3 scale, Color color)
    {
        var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = name;
        block.transform.position = position;
        block.transform.localScale = scale;
        var material = new Material(Shader.Find("Standard"));
        material.color = color;
        block.GetComponent<Renderer>().sharedMaterial = material;
    }

    [MenuItem("Gorrila Run/Configure Quest Android")]
    public static void ConfigureAndroid()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.productName = "Gorrila Run";
        PlayerSettings.applicationIdentifier = "com.thga7171.gorrilarun";
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
        Debug.Log("Quest Android settings configured.");
    }

    public static void BuildQuest()
    {
        ConfigureAndroid();
        if (!System.IO.Directory.Exists("Assets/Scenes") || !System.IO.File.Exists("Assets/Scenes/Main.unity"))
            GenerateScene();
        var options = new BuildPlayerOptions {
            scenes = new[] { "Assets/Scenes/Main.unity" },
            locationPathName = "Build/GorrilaRun-Quest.apk",
            target = BuildTarget.Android,
            options = BuildOptions.Development
        };
        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Quest APK build failed: " + report.summary.result);
    }
}
#endif
