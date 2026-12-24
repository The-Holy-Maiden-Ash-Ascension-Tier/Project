using System.IO;
using UnityEditor;
using UnityEngine;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 灰盒基础构造工具：基础几何、墙体、粒子、Prefab 保存。
    /// 所有模块 Prefab 与关卡场景都只通过这里创建对象，保证命名/静态标记/碰撞策略一致。
    /// </summary>
    public static class Greybox
    {
        public static GameObject CreateRoot(string name)
        {
            return new GameObject(name);
        }

        public static Transform Group(Transform parent, string name)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        public static Transform Marker(Transform parent, string name, Vector3 pos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            return go.transform;
        }

        public static GameObject Prim(PrimitiveType type, Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, bool isStatic = true, bool keepCollider = true)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            Renderer r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            if (!keepCollider)
            {
                Collider c = go.GetComponent<Collider>();
                if (c != null) Object.DestroyImmediate(c);
            }
            if (isStatic) go.isStatic = true;
            return go;
        }

        public static GameObject Box(Transform p, string n, Vector3 c, Vector3 s, Material m, bool isStatic = true)
        {
            return Prim(PrimitiveType.Cube, p, n, c, s, m, isStatic, true);
        }

        public static GameObject DecoBox(Transform p, string n, Vector3 c, Vector3 s, Material m)
        {
            return Prim(PrimitiveType.Cube, p, n, c, s, m, false, false);
        }

        public static GameObject DecoBoxRot(Transform p, string n, Vector3 c, Vector3 s, Vector3 euler, Material m)
        {
            GameObject go = Prim(PrimitiveType.Cube, p, n, c, s, m, false, false);
            go.transform.rotation = Quaternion.Euler(euler);
            return go;
        }

        public static GameObject Cyl(Transform p, string n, Vector3 c, float diameter, float height, Material m, bool isStatic = true, bool keepCollider = true)
        {
            return Prim(PrimitiveType.Cylinder, p, n, c, new Vector3(diameter, height * 0.5f, diameter), m, isStatic, keepCollider);
        }

        public static GameObject DecoCyl(Transform p, string n, Vector3 c, float diameter, float height, Material m)
        {
            return Prim(PrimitiveType.Cylinder, p, n, c, new Vector3(diameter, height * 0.5f, diameter), m, false, false);
        }

        public static GameObject Sph(Transform p, string n, Vector3 c, Vector3 s, Material m, bool isStatic = true, bool keepCollider = true)
        {
            return Prim(PrimitiveType.Sphere, p, n, c, s, m, isStatic, keepCollider);
        }

        public static GameObject DecoSphere(Transform p, string n, Vector3 c, Vector3 s, Material m)
        {
            return Prim(PrimitiveType.Sphere, p, n, c, s, m, false, false);
        }

        public static GameObject WallZ(Transform p, string n, float z, float xCenter, float lengthX, float height, float thickness, Material m, float baseY = 0f)
        {
            return Box(p, n, new Vector3(xCenter, baseY + height * 0.5f, z), new Vector3(lengthX, height, thickness), m);
        }

        public static GameObject WallX(Transform p, string n, float x, float zCenter, float lengthZ, float height, float thickness, Material m, float baseY = 0f)
        {
            return Box(p, n, new Vector3(x, baseY + height * 0.5f, zCenter), new Vector3(thickness, height, lengthZ), m);
        }

        public static ParticleSystem Particles(Transform parent, string name, Vector3 pos, Material mat, Color color, float rate, float life, float sizeMin, float sizeMax, float speedMin, float speedMax, float radius, ParticleSystemShapeType shape, Vector3 boxSize = default(Vector3), float gravityModifier = 0f)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            ParticleSystem ps = go.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.7f, life * 1.3f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
            main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
            main.startColor = color;
            main.maxParticles = Mathf.CeilToInt(rate * life * 1.6f) + 10;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = gravityModifier;

            ParticleSystem.EmissionModule em = ps.emission;
            em.enabled = true;
            em.rateOverTime = rate;

            ParticleSystem.ShapeModule sh = ps.shape;
            sh.enabled = true;
            sh.shapeType = shape;
            if (shape == ParticleSystemShapeType.Box) sh.scale = boxSize;
            else sh.radius = radius;

            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            return ps;
        }

        // ---------------- Prefab 存取 ----------------

        static void EnsureFolderForFile(string assetPath)
        {
            string dir = Path.GetDirectoryName(assetPath).Replace('\\', '/');
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
                AssetDatabase.Refresh();
            }
        }

        /// <summary>把临时构建出来的根对象保存为 Prefab 资产（支持嵌套 Prefab），并销毁临时对象。</summary>
        public static GameObject SavePrefab(GameObject root, string category, string name)
        {
            string path = AssetPaths.Prefab(category, name);
            EnsureFolderForFile(path);
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            if (asset == null) Debug.LogError("[SceneDesign] 保存 Prefab 失败：" + path);
            return asset;
        }

        public static GameObject LoadPrefab(string category, string name)
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(AssetPaths.Prefab(category, name));
            if (asset == null) Debug.LogError("[SceneDesign] 找不到 Prefab：" + AssetPaths.Prefab(category, name));
            return asset;
        }

        /// <summary>实例化 Prefab（保持与源 Prefab 的关联），并按世界坐标摆放。</summary>
        public static GameObject Instantiate(GameObject prefab, Transform parent, Vector3 worldPos, Quaternion? rotation = null, string rename = null)
        {
            if (prefab == null) return null;
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = worldPos;
            if (rotation.HasValue) go.transform.rotation = rotation.Value;
            if (!string.IsNullOrEmpty(rename)) go.name = rename;
            return go;
        }

        public static GameObject Instantiate(string name, string category, Transform parent, Vector3 worldPos, Quaternion? rotation = null, string rename = null)
        {
            return Instantiate(LoadPrefab(category, name), parent, worldPos, rotation, rename);
        }
    }
}
