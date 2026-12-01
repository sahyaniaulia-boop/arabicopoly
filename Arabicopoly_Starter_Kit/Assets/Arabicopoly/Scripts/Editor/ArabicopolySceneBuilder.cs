#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
using Arabicopoly;

public static class ArabicopolySceneBuilder
{
    [MenuItem("Arabicopoly/Create Prototype Scene")]
    public static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject root = new GameObject("Arabicopoly_Game");
        root.AddComponent<QuestionDatabase>();
        root.AddComponent<ArabicopolyPrototype>();

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Desert_Ground";
        ground.transform.localScale = new Vector3(2.4f, 1f, 2.4f);
        ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(
            new Color(0.78f, 0.68f, 0.48f));

        GameObject cameraObject = new GameObject("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.orthographic = true;
        camera.orthographicSize = 12.5f;
        cameraObject.transform.position = new Vector3(0, 18, -15);
        cameraObject.transform.LookAt(Vector3.zero);
        camera.backgroundColor = new Color(0.55f, 0.72f, 0.85f);

        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightObject.transform.rotation = Quaternion.Euler(50, -30, 0);

        Directory.CreateDirectory("Assets/Arabicopoly/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Arabicopoly/Scenes/BoardGame.unity");
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog(
            "Arabicopoly",
            "Scene BoardGame dibuat. Buka scene lalu tekan Play.",
            "OK");
    }

    private static Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.color = color;
        return mat;
    }
}
#endif
