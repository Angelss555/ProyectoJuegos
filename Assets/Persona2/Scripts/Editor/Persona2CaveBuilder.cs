using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Menú "Persona 2" en la barra de Unity.
/// Construye en la escena abierta (CAMPALT):
///   - Interior de la cueva (túneles del paquete Mine + sala del portal)
///   - Cinemática al llegar a la entrada (trigger + tomas de cámara)
///   - Teleporter hacia Backrooms
/// Todo queda dentro de un objeto "P2_Cueva" que se puede borrar y volver a generar.
/// </summary>
public static class Persona2CaveBuilder
{
    const string ROOT = "P2_Cueva";
    const string MAT_FOLDER = "Assets/Persona2/Materials";

    // Prefabs del proyecto (si alguno no existe se usa un cubo/esfera en su lugar)
    const string P_TUNNEL1 = "Assets/Mine/Prefabs/Base/Tunnel1.prefab";
    const string P_TUNNEL2 = "Assets/Mine/Prefabs/Base/Tunnel2.prefab";
    const string P_TUNNEL3 = "Assets/Mine/Prefabs/Base/Tunnel3.prefab";
    const string P_LANTERN = "Assets/Mine/Prefabs/Props/Lantern.prefab";
    const string P_CRATE = "Assets/Mine/Prefabs/Props/Crate.prefab";
    const string P_PICKAXE = "Assets/Mine/Prefabs/Props/Pickaxe.prefab";
    const string P_ORE_BLUE = "Assets/Mine/Prefabs/Rocks/OreBlue.prefab";
    const string P_ORE_RED = "Assets/Mine/Prefabs/Rocks/OreRed.prefab";
    const string P_ORE_GREEN = "Assets/Mine/Prefabs/Rocks/OreGreen.prefab";
    const string P_ROCK1 = "Assets/Mine/Prefabs/Rocks/Rock1.prefab";
    const string P_ROCK2 = "Assets/Mine/Prefabs/Rocks/Rock2.prefab";
    const string P_BIG_ROCK = "Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Rocks/PT_Generic_Rock_01.prefab";
    const string P_CRYSTAL = "Assets/URP GanzSe Free Camping Props/Prefabs/MP_Crystal_Type1_Color1.prefab";
    const string M_STONE = "Assets/Mine/Models/Base/Materials/Stone.mat";
    const string M_PIEDRA = "Assets/Materials/Piedra.mat";

    const float PIECE_LEN = 12f;   // largo de cada túnel del paquete Mine
    const int TUNNEL_PIECES = 5;   // 5 x 12 = 60 m de túnel

    // ───────────────────────────── MENÚ ─────────────────────────────

    [MenuItem("Persona 2/Construir cueva completa (interior + cinemática + portal)", priority = 1)]
    public static void BuildAll()
    {
        Transform entrance = FindEntrance();
        if (entrance == null)
        {
            EditorUtility.DisplayDialog("Persona 2",
                "No encontré el objeto 'TunelCueva'.\n\nSelecciona en la Jerarquía el objeto de la ENTRADA de la cueva y vuelve a usar el menú.",
                "OK");
            return;
        }

        ClearGenerated();
        var root = new GameObject(ROOT).transform;

        Vector3 origin = InteriorOrigin();
        Transform spawn = BuildInterior(root, origin, out Transform portalRoot);
        BuildCutscene(root, entrance, spawn);

        Undo.RegisterCreatedObjectUndo(root.gameObject, "Persona 2: Cueva");
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = root.gameObject;

        Debug.Log($"[Persona 2] Cueva generada. Interior en {origin}. Recuerda guardar la escena (Ctrl+S).");
        EditorUtility.DisplayDialog("Persona 2",
            "Listo:\n\n• P2_Cueva/Interior: túneles + sala del portal\n• P2_Cueva/Cinematica: trigger en la entrada + tomas de cámara\n• Portal hacia la escena 'BACKROOMS'\n\n" +
            "Guarda la escena (Ctrl+S). Si la escena de Backrooms todavía no existe usa:\nPersona 2 > Agregar escena destino a Build Settings",
            "OK");
    }

    [MenuItem("Persona 2/Reconstruir solo la cinemática", priority = 2)]
    public static void RebuildCutsceneOnly()
    {
        Transform entrance = FindEntrance();
        var root = GameObject.Find(ROOT);
        if (root == null || entrance == null) { BuildAll(); return; }

        var old = root.transform.Find("Cinematica");
        if (old) Undo.DestroyObjectImmediate(old.gameObject);
        var spawn = root.transform.Find("Interior/Spawn_Interior");
        BuildCutscene(root.transform, entrance, spawn);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    [MenuItem("Persona 2/Ver el interior en la Scene view", priority = 20)]
    public static void FrameInterior()
    {
        var t = GameObject.Find(ROOT + "/Interior");
        if (t == null) { Debug.LogWarning("[Persona 2] Primero genera la cueva."); return; }
        Selection.activeGameObject = t;
        SceneView.lastActiveSceneView?.FrameSelected();
    }

    [MenuItem("Persona 2/Agregar escena destino a Build Settings", priority = 21)]
    public static void AddTargetSceneToBuild()
    {
        var portal = Object.FindObjectOfType<BackroomsPortal>();
        string sceneName = portal != null ? portal.sceneName : "BACKROOMS";

        string path = AssetDatabase.FindAssets(sceneName + " t:Scene")
            .Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault(p => System.IO.Path.GetFileNameWithoutExtension(p) == sceneName);

        if (path == null)
        {
            if (!EditorUtility.DisplayDialog("Persona 2",
                $"No existe una escena llamada '{sceneName}'.\n¿Crear una escena vacía en Assets/Scenes/{sceneName}.unity para que el portal funcione? (Quien hace Backrooms la puede llenar después)",
                "Crear", "Cancelar")) return;

            path = $"Assets/Scenes/{sceneName}.unity";
            var active = SceneManager.GetActiveScene();
            var newScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Additive);
            EditorSceneManager.SaveScene(newScene, path);
            EditorSceneManager.CloseScene(newScene, true);
            SceneManager.SetActiveScene(active);
        }

        var scenes = EditorBuildSettings.scenes.ToList();
        if (!scenes.Any(s => s.path == path))
        {
            scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
        EditorUtility.DisplayDialog("Persona 2", $"'{path}' está en Build Settings.", "OK");
    }

    [MenuItem("Persona 2/Borrar lo generado", priority = 40)]
    public static void ClearGenerated()
    {
        var old = GameObject.Find(ROOT);
        if (old) Undo.DestroyObjectImmediate(old);
    }

    // ─────────────────────────── INTERIOR ───────────────────────────

    static Transform BuildInterior(Transform root, Vector3 O, out Transform portalRoot)
    {
        var rnd = new System.Random(7);
        var interior = Child(root, "Interior");
        interior.position = O;

        Material stone = AssetDatabase.LoadAssetAtPath<Material>(M_STONE)
                         ?? AssetDatabase.LoadAssetAtPath<Material>(M_PIEDRA)
                         ?? GetMat("P2_Roca", new Color(0.3f, 0.28f, 0.26f), Color.black);

        // 1) Túneles en línea recta (+Z)
        var tunnels = Child(interior, "Tuneles");
        string[] seq = { P_TUNNEL1, P_TUNNEL2, P_TUNNEL3, P_TUNNEL1, P_TUNNEL2 };
        for (int i = 0; i < TUNNEL_PIECES; i++)
        {
            var go = Spawn(seq[i % seq.Length], tunnels, O + new Vector3(0, 0, PIECE_LEN * i + PIECE_LEN / 2f), 0f, 1f);
            if (go.GetComponentInChildren<Collider>() == null) AddMeshColliders(go);
        }
        float tunnelEnd = PIECE_LEN * TUNNEL_PIECES; // 60

        // Tapa del inicio (detrás de donde aparece el jugador)
        Box(interior, "Pared_Inicio", O + new Vector3(0, 2.5f, -0.3f), new Vector3(8, 7, 0.6f), stone);
        SpawnRock(P_ROCK1, interior, O + new Vector3(-1.1f, 0, 0.8f), rnd, 1.1f, Vector3.forward);
        SpawnRock(P_ROCK2, interior, O + new Vector3(1.1f, 0, 0.9f), rnd, 1.1f, Vector3.forward);

        // 2) Utilería del túnel
        var props = Child(interior, "Utileria");
        Spawn(P_CRATE, props, O + new Vector3(1.2f, 0, 4f), 20f, 1f);
        Spawn(P_CRATE, props, O + new Vector3(1.3f, 0, 5.2f), -10f, 1f);
        Spawn(P_PICKAXE, props, O + new Vector3(-1.2f, 0.1f, 6f), 70f, 1f);

        string[] ores = { P_ORE_BLUE, P_ORE_RED, P_ORE_GREEN, P_ROCK1, P_ROCK2 };
        for (float z = 9; z < tunnelEnd - 2; z += 4.5f)
        {
            float side = rnd.NextDouble() > 0.5 ? 1f : -1f;
            // mirando hacia el centro del túnel: el lado hueco queda contra la pared
            SpawnRock(ores[rnd.Next(ores.Length)], props, O + new Vector3(1.3f * side, 0, z), rnd, 0.7f, new Vector3(-side, 0, 0));
        }

        // Faroles colgados cada 10 m, alternando lado
        var lights = Child(interior, "Luces");
        int n = 0;
        for (float z = 5; z < tunnelEnd; z += 10f, n++)
        {
            float side = n % 2 == 0 ? 1f : -1f;
            var lan = Spawn(P_LANTERN, lights, O + new Vector3(1.5f * side, 2.4f, z), side > 0 ? -90f : 90f, 1f);
            EnsureLight(lan, new Color(1f, 0.68f, 0.35f), 1.6f, 9f, flicker: true);
        }

        // 3) Sala del portal
        portalRoot = BuildPortalRoom(interior, O, tunnelEnd, stone, rnd);

        // 4) Zona oscura (niebla) que cubre todo el interior
        var zone = Child(interior, "Zona_Cueva");
        zone.position = O + new Vector3(0, 4, (tunnelEnd + 26) / 2f);
        var zc = zone.gameObject.AddComponent<BoxCollider>();
        zc.isTrigger = true;
        zc.size = new Vector3(30, 14, tunnelEnd + 34);
        zone.gameObject.AddComponent<CaveZone>();

        // 5) Punto donde aparece el jugador
        var spawn = Child(interior, "Spawn_Interior");
        spawn.position = O + new Vector3(0, 1.1f, 2.5f);
        spawn.rotation = Quaternion.identity; // mirando hacia +Z (hacia el fondo)
        return spawn;
    }

    static Transform BuildPortalRoom(Transform interior, Vector3 O, float zStart, Material stone, System.Random rnd)
    {
        var room = Child(interior, "Sala_Portal");
        const float W = 18f, L = 24f, H = 8f, door = 4.2f, doorH = 4f;
        float zc = zStart + L / 2f;

        Box(room, "Piso", O + new Vector3(0, -0.5f, zc), new Vector3(W + 2, 1, L + 2), stone);
        Box(room, "Techo", O + new Vector3(0, H + 0.5f, zc), new Vector3(W + 2, 1, L + 2), stone);
        Box(room, "Pared_Izq", O + new Vector3(-W / 2 - 0.5f, H / 2, zc), new Vector3(1, H + 1, L + 2), stone);
        Box(room, "Pared_Der", O + new Vector3(W / 2 + 0.5f, H / 2, zc), new Vector3(1, H + 1, L + 2), stone);
        Box(room, "Pared_Fondo", O + new Vector3(0, H / 2, zStart + L + 0.5f), new Vector3(W + 2, H + 1, 1), stone);

        // Pared de entrada con hueco para el túnel
        float sideW = (W - door) / 2f;
        Box(room, "Entrada_Izq", O + new Vector3(-(door / 2 + sideW / 2), H / 2, zStart - 0.5f), new Vector3(sideW + 1, H + 1, 1), stone);
        Box(room, "Entrada_Der", O + new Vector3(door / 2 + sideW / 2, H / 2, zStart - 0.5f), new Vector3(sideW + 1, H + 1, 1), stone);
        Box(room, "Entrada_Arriba", O + new Vector3(0, (doorH + H) / 2 + 0.25f, zStart - 0.5f), new Vector3(door, H - doorH + 0.5f, 1), stone);

        // Rocas grandes en las orillas para que no se vea "cuadrada"
        var rocks = Child(room, "Rocas");
        for (int i = 0; i < 14; i++)
        {
            bool left = i % 2 == 0;
            float z = zStart + 2 + (L - 4) * (i / 2) / 6f;
            float size = 1.8f + (float)rnd.NextDouble() * 1.4f;      // entre 1.8 y 3.2 m
            float x = (left ? -1 : 1) * (W / 2 - size / 2 - 0.4f);   // pegada a la pared sin atravesarla
            SpawnRock(P_BIG_ROCK, rocks, O + new Vector3(x, 0, z), rnd, size, new Vector3(-x, 0, 0));
        }
        SpawnRock(P_BIG_ROCK, rocks, O + new Vector3(-6, 0, zStart + L - 2f), rnd, 2.8f, new Vector3(1, 0, -1));
        SpawnRock(P_BIG_ROCK, rocks, O + new Vector3(6, 0, zStart + L - 2f), rnd, 2.8f, new Vector3(-1, 0, -1));

        // Cristales que iluminan la sala
        var crystals = Child(room, "Cristales");
        Vector3[] cpos =
        {
            new Vector3(-7, 0, zStart + 4), new Vector3(7, 0, zStart + 6),
            new Vector3(-6.5f, 0, zStart + 14), new Vector3(6.8f, 0, zStart + 16),
        };
        foreach (var p in cpos)
        {
            var c = Spawn(P_CRYSTAL, crystals, O + p, (float)rnd.NextDouble() * 360f, 1f);
            FitToSize(c, 1.3f, O + p);
            var lgo = new GameObject("Luz_Cristal");
            lgo.transform.SetParent(c.transform, false);
            lgo.transform.localPosition = new Vector3(0, 1f, 0);
            EnsureLight(lgo, new Color(0.35f, 0.55f, 1f), 1.8f, 8f, flicker: true);
        }

        // ── Portal hacia Backrooms ──
        var portal = Child(room, "Portal_Backrooms");
        portal.position = O + new Vector3(0, 0, zStart + L - 4f);

        var frameMat = GetMat("P2_PortalMarco", new Color(0.25f, 0.22f, 0.12f), new Color(1.6f, 1.3f, 0.35f));
        var surfMat = GetMat("P2_PortalSuperficie", new Color(1f, 0.93f, 0.55f), Color.black, unlit: true);

        Box(portal, "Marco_Izq", portal.position + new Vector3(-1.35f, 1.7f, 0), new Vector3(0.35f, 3.4f, 0.35f), frameMat);
        Box(portal, "Marco_Der", portal.position + new Vector3(1.35f, 1.7f, 0), new Vector3(0.35f, 3.4f, 0.35f), frameMat);
        Box(portal, "Marco_Arriba", portal.position + new Vector3(0, 3.5f, 0), new Vector3(3.05f, 0.35f, 0.35f), frameMat);

        var surface = GameObject.CreatePrimitive(PrimitiveType.Quad);
        surface.name = "Superficie";
        surface.transform.SetParent(portal, false);
        surface.transform.position = portal.position + new Vector3(0, 1.7f, 0);
        surface.transform.localScale = new Vector3(2.35f, 3.3f, 1f);
        Object.DestroyImmediate(surface.GetComponent<Collider>());
        surface.GetComponent<Renderer>().sharedMaterial = surfMat;

        var glowGO = new GameObject("Luz_Portal");
        glowGO.transform.SetParent(portal, false);
        glowGO.transform.position = portal.position + new Vector3(0, 1.8f, -1.2f);
        var glow = EnsureLight(glowGO, new Color(1f, 0.9f, 0.45f), 3f, 12f, flicker: false);

        AddPortalParticles(portal, portal.position + new Vector3(0, 1.7f, -0.2f));

        var trig = Child(portal, "Trigger_Portal");
        trig.position = portal.position + new Vector3(0, 1.5f, 0);
        var bc = trig.gameObject.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(2.4f, 3f, 1.2f);
        var bp = trig.gameObject.AddComponent<BackroomsPortal>();
        bp.sceneName = "BACKROOMS";
        bp.glowLight = glow;
        bp.enterMessage = "...";

        return portal;
    }

    static void AddPortalParticles(Transform parent, Vector3 pos)
    {
        var go = new GameObject("Particulas_Portal");
        go.transform.SetParent(parent, false);
        go.transform.position = pos;

        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 3f;
        main.startSpeed = 0.25f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.09f);
        main.startColor = new Color(1f, 0.92f, 0.5f, 0.9f);
        main.maxParticles = 200;
        main.gravityModifier = -0.02f;

        var em = ps.emission;
        em.rateOverTime = 25f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(2.3f, 3.2f, 0.2f);

        var r = go.GetComponent<ParticleSystemRenderer>();
        var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (sh != null)
        {
            var m = GetMat("P2_Particula", new Color(1f, 0.92f, 0.5f), Color.black, unlit: true, shaderOverride: sh);
            r.sharedMaterial = m;
        }
    }

    // ─────────────────────────── CINEMÁTICA ───────────────────────────

    static void BuildCutscene(Transform root, Transform entrance, Transform spawn)
    {
        var cin = Child(root, "Cinematica");

        // Dirección "hacia afuera" de la cueva = hacia el campamento
        Vector3 cave = EntranceCenter(entrance, out Bounds b);
        Vector3 camp = CampPoint();
        Vector3 dirOut = camp - cave; dirOut.y = 0;
        if (dirOut.sqrMagnitude < 0.01f) dirOut = -entrance.forward;
        dirOut.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, dirOut);

        float along = Mathf.Abs(b.extents.x * dirOut.x) + Mathf.Abs(b.extents.z * dirOut.z);
        Vector3 mouth = cave + dirOut * along;
        mouth.y = Ground(mouth);

        // Trigger un poco antes de la boca
        var trig = Child(cin, "Trigger_Cinematica");
        trig.position = G(mouth + dirOut * 5f, 2f);
        trig.rotation = Quaternion.LookRotation(-dirOut);
        var bc = trig.gameObject.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(9f, 5f, 3f);
        var cs = trig.gameObject.AddComponent<CaveDiscoveryCutscene>();

        // Tomas de cámara
        var tomas = Child(cin, "Tomas");
        Transform lookCave = Point(tomas, "Mira_Cueva", cave + Vector3.up * 1.5f);
        Transform lookInside = Point(tomas, "Mira_Adentro", G(mouth - dirOut * 10f, 1.4f));

        var s1 = new CaveDiscoveryCutscene.Shot
        {
            from = Point(tomas, "T1_Desde", G(mouth + dirOut * 26f + right * 9f, 8f)),
            to = Point(tomas, "T1_Hasta", G(mouth + dirOut * 16f + right * 3f, 4.5f)),
            lookAt = lookCave,
            duration = 4.5f,
            subtitle = "¿Qué es eso...? Esa cueva no estaba en el mapa."
        };
        var s2 = new CaveDiscoveryCutscene.Shot
        {
            from = Point(tomas, "T2_Desde", G(mouth + dirOut * 8f - right * 2f, 1.7f)),
            to = Point(tomas, "T2_Hasta", G(mouth + dirOut * 3f, 1.6f)),
            lookAt = lookInside,
            duration = 4f,
            subtitle = "Sale aire frío de adentro... y se escucha un zumbido."
        };
        var s3 = new CaveDiscoveryCutscene.Shot
        {
            from = Point(tomas, "T3_Desde", G(mouth + dirOut * 1f, 1.6f)),
            to = Point(tomas, "T3_Hasta", G(mouth - dirOut * 3f, 1.6f)),
            lookAt = lookInside,
            duration = 2.5f,
            subtitle = "Voy a entrar."
        };

        cs.shots = new[] { s1, s2, s3 };
        cs.teleportTarget = spawn;
        cs.messageAfter = "Sigue el túnel...";
        EditorUtility.SetDirty(cs);
    }

    // ─────────────────────────── AYUDANTES ───────────────────────────

    static Transform FindEntrance()
    {
        var go = GameObject.Find("TunelCueva");
        if (go == null && Selection.activeGameObject != null) go = Selection.activeGameObject;
        return go ? go.transform : null;
    }

    static Vector3 EntranceCenter(Transform t, out Bounds b)
    {
        var rends = t.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) { b = new Bounds(t.position, Vector3.one * 4); return t.position; }
        b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        return b.center;
    }

    static Vector3 CampPoint()
    {
        foreach (var name in new[] { "FCP_Campfire_Type1_Color1", "Tienda AZUL", "Player" })
        {
            var g = GameObject.Find(name);
            if (g) return g.transform.position;
        }
        return Vector3.zero;
    }

    static Vector3 InteriorOrigin()
    {
        var t = Terrain.activeTerrain;
        if (t != null)
        {
            Vector3 p = t.GetPosition();
            Vector3 s = t.terrainData.size;
            return new Vector3(p.x + s.x + 300f, p.y + 40f, p.z + s.z * 0.5f);
        }
        return new Vector3(2000f, 50f, 0f);
    }

    static float Ground(Vector3 p)
    {
        var t = Terrain.activeTerrain;
        if (t != null) return t.SampleHeight(p) + t.GetPosition().y;
        if (Physics.Raycast(p + Vector3.up * 300f, Vector3.down, out var hit, 1000f)) return hit.point.y;
        return p.y;
    }

    static Vector3 G(Vector3 p, float height) => new Vector3(p.x, Ground(p) + height, p.z);

    static Transform Child(Transform parent, string name)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        return t;
    }

    static Transform Point(Transform parent, string name, Vector3 pos)
    {
        var t = Child(parent, name);
        t.position = pos;
        return t;
    }

    static GameObject Spawn(string prefabPath, Transform parent, Vector3 pos, float yaw, float scale)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        GameObject go;
        if (prefab != null)
        {
            go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        }
        else
        {
            Debug.LogWarning($"[Persona 2] No encontré {prefabPath}, uso un cubo.");
            go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = System.IO.Path.GetFileNameWithoutExtension(prefabPath) + "_(faltante)";
            go.transform.SetParent(parent, false);
        }
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(0, yaw, 0) * go.transform.rotation;
        go.transform.localScale *= scale;
        return go;
    }

    /// <summary>
    /// Pone una roca y la ajusta para que su lado más grande mida "size" metros,
    /// apoyada en el piso (pos.y) y centrada en pos.x/pos.z.
    /// Así no importa si el modelo original viene gigante o diminuto.
    /// </summary>
    static GameObject SpawnRock(string path, Transform parent, Vector3 pos, System.Random rnd, float size, Vector3 faceDir)
    {
        var go = Spawn(path, parent, pos, (float)rnd.NextDouble() * 360f, 1f);
        FaceShellToward(go, faceDir);
        FitToSize(go, size, pos);
        if (go.GetComponentInChildren<Collider>() == null) AddMeshColliders(go);
        return go;
    }

    /// <summary>
    /// Algunos modelos (los minerales del paquete Mine) son "media piedra": solo tienen
    /// la cara de adelante. Esto calcula hacia dónde mira la parte que sí tiene caras
    /// y gira la roca para que mire hacia faceDir (el lado hueco queda contra la pared).
    /// Si la roca es completa (cerrada) no hace nada.
    /// </summary>
    static void FaceShellToward(GameObject go, Vector3 faceDir)
    {
        faceDir.y = 0;
        if (faceDir.sqrMagnitude < 0.0001f) return;

        Vector3 sum = Vector3.zero;
        float area = 0f;
        foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
        {
            var mesh = mf.sharedMesh;
            if (mesh == null) continue;
            var v = mesh.vertices;
            var tris = mesh.triangles;
            var tr = mf.transform;
            for (int i = 0; i + 2 < tris.Length; i += 3)
            {
                Vector3 a = tr.TransformPoint(v[tris[i]]);
                Vector3 b = tr.TransformPoint(v[tris[i + 1]]);
                Vector3 c = tr.TransformPoint(v[tris[i + 2]]);
                Vector3 n = Vector3.Cross(b - a, c - a);
                sum += n;
                area += n.magnitude;
            }
        }
        sum.y = 0;
        if (area <= 0f || sum.magnitude < 0.1f * area) return; // roca completa

        float angle = Vector3.SignedAngle(sum, faceDir, Vector3.up);
        go.transform.Rotate(0f, angle, 0f, Space.World);
    }

    static void FitToSize(GameObject go, float size, Vector3 floorPos)
    {
        var rends = go.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) return;

        Bounds b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        float biggest = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
        if (biggest < 0.0001f) return;

        go.transform.localScale *= size / biggest;

        // Recalcular y acomodar: centrado en X/Z y la base tocando el piso (un poco enterrada)
        b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        Vector3 offset = new Vector3(floorPos.x - b.center.x, floorPos.y - b.min.y - size * 0.1f, floorPos.z - b.center.z);
        go.transform.position += offset;
    }

    static void AddMeshColliders(GameObject go)
    {
        foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
            if (mf.sharedMesh != null && mf.GetComponent<Collider>() == null)
                mf.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
    }

    static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 size, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = size;
        if (mat) go.GetComponent<Renderer>().sharedMaterial = mat;
        GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
        return go;
    }

    static Light EnsureLight(GameObject go, Color color, float intensity, float range, bool flicker)
    {
        var l = go.GetComponentInChildren<Light>();
        if (l == null) l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensity;
        l.range = range;
        l.shadows = LightShadows.None;
        if (flicker && l.GetComponent<LightFlicker>() == null) l.gameObject.AddComponent<LightFlicker>();
        return l;
    }

    static Material GetMat(string name, Color baseColor, Color emission, bool unlit = false, Shader shaderOverride = null)
    {
        if (!AssetDatabase.IsValidFolder(MAT_FOLDER))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Persona2")) AssetDatabase.CreateFolder("Assets", "Persona2");
            AssetDatabase.CreateFolder("Assets/Persona2", "Materials");
        }
        string path = $"{MAT_FOLDER}/{name}.mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        Shader sh = shaderOverride
                    ?? Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit")
                    ?? Shader.Find("Standard");
        var m = new Material(sh);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", baseColor);
        if (m.HasProperty("_Color")) m.SetColor("_Color", baseColor);
        if (emission != Color.black && m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        AssetDatabase.CreateAsset(m, path);
        return m;
    }
}
