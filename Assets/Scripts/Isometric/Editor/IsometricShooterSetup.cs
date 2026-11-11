using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;

public static class IsometricShooterSetup
{
    private const string Root = "Assets/Scripts/Isometric";
    [MenuItem("Tools/Isometric Shooter/Set Up Current Scene")]
    public static void Install()
    {
        if (EditorApplication.isPlaying) return;
        PlayerController player = Object.FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include);
        Camera camera = Camera.main ? Camera.main : Object.FindFirstObjectByType<Camera>(FindObjectsInactive.Include);
        if (!player || !camera) { Debug.LogError("Isometric setup needs a PlayerController and a Camera."); return; }
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Set up isometric mouse shooter");
        foreach (Transform start in new[] { player.transform, camera.transform })
        {
            for (Transform node = start; node; node = node.parent)
            {
                if (node.gameObject.activeSelf) continue;
                Undo.RecordObject(node.gameObject, "Activate gameplay object");
                node.gameObject.SetActive(true);
                PrefabUtility.RecordPrefabInstancePropertyModifications(node.gameObject);
            }
        }
        CameraFollow legacyFollow = camera.GetComponentInParent<CameraFollow>(true);
        if (legacyFollow)
        {
            Undo.RecordObject(legacyFollow, "Enable gameplay camera target");
            legacyFollow.enabled = true;
            PrefabUtility.RecordPrefabInstancePropertyModifications(legacyFollow);
        }
        Undo.RecordObject(player, "Enable mouse aiming");
        player.useIsometricMouseAim = true;
        PrefabUtility.RecordPrefabInstancePropertyModifications(player);
        foreach (CameraController controller in camera.GetComponentsInParent<CameraController>(true))
        {
            Undo.RecordObject(controller, "Use fixed isometric camera");
            controller.enabled = false;
            PrefabUtility.RecordPrefabInstancePropertyModifications(controller);
        }
        IsometricFollowCamera follow = camera.GetComponent<IsometricFollowCamera>();
        if (!follow) follow = Undo.AddComponent<IsometricFollowCamera>(camera.gameObject);
        Undo.RecordObject(follow, "Assign camera target");
        follow.target = player.transform;
        Undo.RecordObject(camera, "Configure camera clipping");

        camera.orthographicSize = follow.orthographicSize;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 300f;
        PrefabUtility.RecordPrefabInstancePropertyModifications(camera);
        Undo.RecordObject(camera.transform, "Position isometric camera");
        follow.ApplyPose(true);
        PrefabUtility.RecordPrefabInstancePropertyModifications(camera.transform);

        Material gold = MaterialAt("BulletGold", new Color(1f, 0.72f, 0.15f), true);
        Material dark = MaterialAt("Barrel", new Color(0.13f, 0.19f, 0.24f), false);
        IsometricBullet bullet = AssetDatabase.LoadAssetAtPath<IsometricBullet>(Root + "/Bullet.prefab");
        if (!bullet)
        {
            GameObject source = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            source.name = "Bullet";
            Object.DestroyImmediate(source.GetComponent<Collider>());
            source.transform.localScale = Vector3.one * 0.18f;
            source.GetComponent<Renderer>().sharedMaterial = gold;
            source.AddComponent<IsometricBullet>();
            TrailRenderer trail = source.AddComponent<TrailRenderer>();
            trail.sharedMaterial = gold;
            trail.time = 0.09f;
            trail.startWidth = 0.12f;
            trail.endWidth = 0f;
            trail.minVertexDistance = 0.03f;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            bullet = PrefabUtility.SaveAsPrefabAsset(source, Root + "/Bullet.prefab").GetComponent<IsometricBullet>();
            Object.DestroyImmediate(source);
        }
        IsometricMouseCombat combat = player.GetComponent<IsometricMouseCombat>();
        if (!combat) combat = Undo.AddComponent<IsometricMouseCombat>(player.gameObject);
        Undo.RecordObject(combat, "Configure mouse combat");
        Transform pivot = player.transform.Find("Mouse Aim");
        if (!pivot)
        {
            GameObject obj = new GameObject("Mouse Aim");
            Undo.RegisterCreatedObjectUndo(obj, "Create aim pivot");
            Undo.SetTransformParent(obj.transform, player.transform, "Parent aim pivot");
            pivot = obj.transform;
            pivot.localPosition = new Vector3(0, 0.3f, 0);
            pivot.localRotation = Quaternion.identity;
        }
        Transform barrel = pivot.Find("Barrel");
        if (!barrel)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = "Barrel";
            Object.DestroyImmediate(obj.GetComponent<Collider>());
            Undo.RegisterCreatedObjectUndo(obj, "Create barrel");
            Undo.SetTransformParent(obj.transform, pivot, "Parent barrel");
            barrel = obj.transform;
            barrel.localPosition = new Vector3(0, 0, 0.65f);
            barrel.localRotation = Quaternion.identity;
            barrel.localScale = new Vector3(0.17f, 0.17f, 0.8f);
            obj.GetComponent<Renderer>().sharedMaterial = dark;
        }
        Transform muzzle = pivot.Find("Muzzle");
        if (!muzzle)
        {
            GameObject obj = new GameObject("Muzzle");
            Undo.RegisterCreatedObjectUndo(obj, "Create muzzle");
            Undo.SetTransformParent(obj.transform, pivot, "Parent muzzle");
            muzzle = obj.transform;
            muzzle.localPosition = new Vector3(0, 0, 1.1f);
            muzzle.localRotation = Quaternion.identity;
        }
        // Adopt the existing capsule as the player's visible body, if it is still a standalone prop.
        GameObject character = GameObject.Find("Character");
        if (character && character.transform.parent == null && !character.GetComponent<PlayerController>())
        {
            Undo.SetTransformParent(character.transform, pivot, "Attach character body to player");
            Undo.RecordObject(character.transform, "Position character body");
            character.transform.localPosition = new Vector3(0, -0.3f, 0);
            character.transform.localRotation = Quaternion.identity;
            character.transform.localScale = new Vector3(0.65f, 0.65f, 0.65f);
            foreach (Collider collider in character.GetComponentsInChildren<Collider>())
            { Undo.RecordObject(collider, "Use player collision body"); collider.enabled = false; }
        }
        if (pivot.GetComponentInChildren<MeshRenderer>())
        {
            Transform sprites = player.transform.Find("Sprites");
            if (sprites)
                foreach (Renderer renderer in sprites.GetComponentsInChildren<Renderer>(true))
                {
                    Undo.RecordObject(renderer, "Hide superseded player graphic");
                    renderer.enabled = false;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                }
        }
        combat.aimCamera = camera;
        combat.aimPivot = pivot;
        combat.muzzle = muzzle;
        combat.bulletPrefab = bullet;
        EditorUtility.SetDirty(combat);
        EditorUtility.SetDirty(follow);
        EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        EditorSceneManager.SaveScene(player.gameObject.scene);
        AssetDatabase.SaveAssets();
        Undo.CollapseUndoOperations(group);
        Selection.activeGameObject = player.gameObject;
        Debug.Log("Isometric shooter ready: WASD movement, mouse aiming, left click to fire, Escape to pause.");
    }
    private static Material MaterialAt(string name, Color color, bool unlit)
    {
        string path = Root + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material) return material;
        Shader shader = Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        material = new Material(shader);
        material.SetColor("_BaseColor", color);
        material.color = color;
        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}




