using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ShengNv.EditorTools
{
    /// <summary>
    /// 材质调色板：所有灰盒材质的唯一来源（按 Environment / Emissive / Characters / VFX 分类）。
    /// 颜色、发光、粒子材质都集中在这里调，Prefab 与场景只引用不创建。
    /// </summary>
    public static class MaterialLibrary
    {
        static Dictionary<string, Material> cache;

        public static void Reset()
        {
            cache = new Dictionary<string, Material>();
        }

        static Material Ensure(string key, MaterialCategory category, string name, Color color, float smoothness, float metallic, Color? emission, float emissionIntensity)
        {
            if (cache == null) cache = new Dictionary<string, Material>();
            if (cache.TryGetValue(key, out Material existing) && existing != null) return existing;

            Directory.CreateDirectory(Path.Combine(Application.dataPath, "_Project/Art/Materials/" + category));
            string path = AssetPaths.Material(category, name);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.color = color;
            mat.SetFloat("_Glossiness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value * emissionIntensity);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            EditorUtility.SetDirty(mat);
            cache[key] = mat;
            return mat;
        }

        static Material Mat(MaterialCategory category, string name, Color color, float smoothness = 0.15f, float metallic = 0f, Color? emission = null, float emissionIntensity = 1f)
        {
            return Ensure(category + "/" + name, category, name, color, smoothness, metallic, emission, emissionIntensity);
        }

        static Material Particle(string name, Color color, bool additive)
        {
            string key = "VFX/" + name;
            if (cache == null) cache = new Dictionary<string, Material>();
            if (cache.TryGetValue(key, out Material existing) && existing != null) return existing;

            Directory.CreateDirectory(Path.Combine(Application.dataPath, "_Project/Art/Materials/VFX"));
            string path = AssetPaths.Material(MaterialCategory.VFX, name);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader shader = Shader.Find(additive ? "Legacy Shaders/Particles/Additive" : "Legacy Shaders/Particles/Alpha Blended");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.color = color;
            if (mat.HasProperty("_TintColor")) mat.SetColor("_TintColor", color);
            Texture2D soft = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetPaths.Texture("Generated", "tex_fx_soft"));
            if (soft != null) mat.SetTexture("_MainTex", soft);
            EditorUtility.SetDirty(mat);
            cache[key] = mat;
            return mat;
        }

        // ---------------- Environment ----------------
        public static Material GroundHell => Textured(MaterialCategory.Environment, "ground_hell", "tex_basalt_ground", 0.25f, new Color(1.0f, 0.94f, 0.9f), 0.2f, 0f, null, 1f, 0.45f, 0.12f);
        public static Material GroundMortal => Mat(MaterialCategory.Environment, "ground_mortal", new Color(0.27f, 0.25f, 0.22f), 0.25f);
        public static Material WallHellDark => Textured(MaterialCategory.Environment, "wall_hell_dark", "tex_stone_wall", 0.24f, new Color(0.68f, 0.59f, 0.54f), 0.14f, 0f, null, 1f, 0.4f);
        public static Material WallHellStone => Textured(MaterialCategory.Environment, "wall_hell_stone", "tex_stone_wall", 0.28f, new Color(0.80f, 0.72f, 0.66f), 0.18f, 0f, null, 1f, 0.35f);
        public static Material WallHellHouse => Textured(MaterialCategory.Environment, "wall_hell_house", "tex_stone_wall", 0.22f, new Color(0.74f, 0.65f, 0.60f), 0.12f, 0f, null, 1f, 0.4f);
        public static Material WallHellHouse2 => Textured(MaterialCategory.Environment, "wall_hell_house2", "tex_stone_wall", 0.22f, new Color(0.56f, 0.49f, 0.45f), 0.12f, 0f, null, 1f, 0.4f);
        public static Material WallMortalPlaster => Mat(MaterialCategory.Environment, "wall_mortal_plaster", new Color(0.62f, 0.57f, 0.48f), 0.1f);
        public static Material WallMortalStone => Mat(MaterialCategory.Environment, "wall_mortal_stone", new Color(0.45f, 0.42f, 0.38f), 0.12f);
        public static Material WallRuin => Mat(MaterialCategory.Environment, "wall_ruin", new Color(0.34f, 0.33f, 0.31f), 0.12f);
        public static Material RoofHell => Textured(MaterialCategory.Environment, "roof_hell", "tex_roof_slate", 0.34f, new Color(0.85f, 0.82f, 0.82f), 0.3f, 0f, null, 1f, 0.35f);
        public static Material RoofMortal => Mat(MaterialCategory.Environment, "roof_mortal", new Color(0.33f, 0.18f, 0.14f), 0.1f);
        public static Material WoodDark => Textured(MaterialCategory.Environment, "wood_dark", "tex_wood_charred", 0.5f, new Color(0.95f, 0.9f, 0.85f), 0.12f, 0f, null, 1f, 0.3f);
        public static Material WoodLight => Mat(MaterialCategory.Environment, "wood_light", new Color(0.42f, 0.30f, 0.18f), 0.15f);
        public static Material WoodCharred => Textured(MaterialCategory.Environment, "wood_charred", "tex_wood_charred", 0.5f, new Color(0.75f, 0.7f, 0.66f), 0.1f, 0f, null, 1f, 0.3f);
        public static Material Ash => Textured(MaterialCategory.Environment, "ash", "tex_ash", 0.4f, new Color(0.95f, 0.93f, 0.9f), 0.08f, 0f, null, 1f, 0.35f);
        public static Material Grass => Mat(MaterialCategory.Environment, "grass", new Color(0.18f, 0.28f, 0.12f), 0.1f);
        public static Material FlowerWithered => Mat(MaterialCategory.Environment, "flower_withered", new Color(0.55f, 0.45f, 0.3f), 0.1f);
        public static Material ClothLight => Mat(MaterialCategory.Environment, "cloth_light", new Color(0.78f, 0.74f, 0.66f), 0.1f);
        public static Material ClothRed => Mat(MaterialCategory.Environment, "cloth_red", new Color(0.45f, 0.12f, 0.1f), 0.1f);
        public static Material FlagWhite => Mat(MaterialCategory.Environment, "flag_white", new Color(0.93f, 0.93f, 0.9f), 0.15f);
        public static Material MudPuddle => Mat(MaterialCategory.Environment, "mud_puddle", new Color(0.12f, 0.13f, 0.15f), 0.85f);
        public static Material ChurchStoneHell => Textured(MaterialCategory.Environment, "church_stone_hell", "tex_church_stone", 0.25f, new Color(0.88f, 0.81f, 0.76f), 0.14f, 0f, null, 1f, 0.4f);
        public static Material ChurchStoneRuin => Mat(MaterialCategory.Environment, "church_stone_ruin", new Color(0.40f, 0.39f, 0.37f), 0.1f);
        public static Material CathedralStone => Mat(MaterialCategory.Environment, "cathedral_stone", new Color(0.64f, 0.65f, 0.66f), 0.35f);
        public static Material CathedralDark => Mat(MaterialCategory.Environment, "cathedral_stone_dark", new Color(0.46f, 0.47f, 0.49f), 0.3f);
        public static Material OrphanageWall => Mat(MaterialCategory.Environment, "orphanage_wall", new Color(0.58f, 0.53f, 0.45f), 0.1f);
        public static Material SealDoor => Mat(MaterialCategory.Environment, "seal_door", new Color(0.72f, 0.7f, 0.66f), 0.45f);
        public static Material WindowHellDark => Mat(MaterialCategory.Environment, "window_hell_dark", new Color(0.03f, 0.03f, 0.03f), 0.2f);
        public static Material CelestialMarble => Mat(MaterialCategory.Environment, "celestial_marble", new Color(0.74f, 0.76f, 0.82f), 0.5f);
        public static Material CelestialMarbleDark => Mat(MaterialCategory.Environment, "celestial_marble_dark", new Color(0.46f, 0.49f, 0.56f), 0.4f);
        public static Material CelestialGold => Mat(MaterialCategory.Environment, "celestial_gold", new Color(0.85f, 0.74f, 0.42f), 0.75f, 0.8f, new Color(0.6f, 0.5f, 0.25f), 0.4f);
        public static Material CelestialAngel => Mat(MaterialCategory.Environment, "celestial_angel", new Color(0.9f, 0.9f, 0.92f), 0.4f, 0f, new Color(0.6f, 0.65f, 0.75f), 0.5f);

        // ---------------- Emissive ----------------
        public static Material WindowMortalLit => Mat(MaterialCategory.Emissive, "window_mortal_lit", new Color(0.95f, 0.72f, 0.38f), 0.2f, 0f, new Color(1f, 0.62f, 0.25f), 1.5f);
        public static Material FireEmissive => Mat(MaterialCategory.Emissive, "fire_emissive", new Color(1f, 0.5f, 0.15f), 0.1f, 0f, new Color(1f, 0.42f, 0.1f), 2.2f);
        public static Material StainedHell => Mat(MaterialCategory.Emissive, "stained_glass_hell", new Color(0.35f, 0.25f, 0.65f), 0.3f, 0f, new Color(0.45f, 0.3f, 0.9f), 1.3f);
        public static Material StainedBrokenWing => Mat(MaterialCategory.Emissive, "stained_glass_brokenwing", new Color(0.85f, 0.8f, 0.7f), 0.3f, 0f, new Color(0.95f, 0.88f, 0.72f), 1.2f);
        public static Material StainedRuin => Mat(MaterialCategory.Emissive, "stained_glass_ruin", new Color(0.3f, 0.32f, 0.4f), 0.3f, 0f, new Color(0.4f, 0.45f, 0.6f), 0.5f);
        public static Material StainedWhite => Mat(MaterialCategory.Emissive, "stained_glass_white", new Color(0.85f, 0.88f, 0.95f), 0.3f, 0f, new Color(0.85f, 0.9f, 1f), 1.6f);
        public static Material PickupGlow => Mat(MaterialCategory.Emissive, "pickup_glow", new Color(0.95f, 0.85f, 0.5f), 0.3f, 0f, new Color(1f, 0.85f, 0.45f), 1.8f);
        public static Material InteractMarker => Mat(MaterialCategory.Emissive, "interact_marker", new Color(1f, 0.86f, 0.45f), 0.2f, 0f, new Color(1f, 0.82f, 0.35f), 2.2f);
        public static Material PortalGlow => Mat(MaterialCategory.Emissive, "portal_glow", new Color(1f, 0.6f, 0.25f), 0.2f, 0f, new Color(1f, 0.55f, 0.2f), 2.4f);
        public static Material PortalGlowWhite => Mat(MaterialCategory.Emissive, "portal_glow_white", new Color(0.9f, 0.93f, 1f), 0.3f, 0f, new Color(0.85f, 0.9f, 1f), 2.2f);
        public static Material CelestialGlow => Mat(MaterialCategory.Emissive, "celestial_glow", new Color(0.95f, 0.97f, 1f), 0.3f, 0f, new Color(0.85f, 0.92f, 1f), 1.5f);
        public static Material SealDark => Mat(MaterialCategory.Emissive, "seal_dark", new Color(0.08f, 0.07f, 0.06f), 0.5f, 0.7f, new Color(0.35f, 0.18f, 0.05f), 0.8f);
        public static Material SealLight => Mat(MaterialCategory.Emissive, "seal_light", new Color(0.95f, 0.92f, 0.8f), 0.55f, 0.4f, new Color(1f, 0.92f, 0.7f), 1.4f);
        public static Material TallyMark => Mat(MaterialCategory.Emissive, "tally_mark", new Color(0.85f, 0.82f, 0.75f), 0.1f, 0f, new Color(0.8f, 0.75f, 0.65f), 0.6f);
        public static Material ChoiceBurn => Mat(MaterialCategory.Emissive, "choice_burn", new Color(0.75f, 0.25f, 0.1f), 0.2f, 0f, new Color(0.9f, 0.3f, 0.1f), 1.2f);
        public static Material ChoiceStop => Mat(MaterialCategory.Emissive, "choice_stop", new Color(0.7f, 0.78f, 0.9f), 0.3f, 0f, new Color(0.6f, 0.7f, 0.95f), 1.0f);

        public static Material SulfurEmissive => Mat(MaterialCategory.Emissive, "sulfur_emissive", new Color(0.55f, 0.78f, 1.0f), 0.3f, 0f, new Color(0.32f, 0.60f, 1.0f), 2.4f);
        /// <summary>熔岩发光体：墙面岩流鼓包 / 墙脚熔池 / 地面岩浆核的立体发光块。</summary>
        public static Material LavaGlow => Mat(MaterialCategory.Emissive, "lava_glow", new Color(0.92f, 0.30f, 0.08f), 0.35f, 0f, new Color(1.00f, 0.42f, 0.10f), 2.8f);

        // ---------------- Characters ----------------
        public static Material PlayerBody => Mat(MaterialCategory.Characters, "player_body", new Color(0.78f, 0.74f, 0.68f), 0.2f);
        public static Material NpcGhost => Mat(MaterialCategory.Characters, "npc_ghost", new Color(0.45f, 0.55f, 0.65f), 0.2f, 0f, new Color(0.4f, 0.55f, 0.75f), 1.2f);
        public static Material NpcMortal => Mat(MaterialCategory.Characters, "npc_mortal", new Color(0.6f, 0.5f, 0.38f), 0.12f);
        public static Material NpcClerk => Mat(MaterialCategory.Characters, "npc_clerk", new Color(0.35f, 0.35f, 0.42f), 0.12f);
        public static Material BossGuardian => Mat(MaterialCategory.Characters, "boss_guardian", new Color(0.35f, 0.12f, 0.08f), 0.15f, 0.1f, new Color(0.6f, 0.18f, 0.06f), 1.0f);
        public static Material BossBishop => Mat(MaterialCategory.Characters, "boss_bishop", new Color(0.55f, 0.12f, 0.15f), 0.2f, 0.1f, new Color(0.5f, 0.1f, 0.12f), 0.9f);
        public static Material BossSaint => Mat(MaterialCategory.Characters, "boss_saint_placeholder", new Color(0.72f, 0.8f, 0.95f), 0.3f, 0f, new Color(0.45f, 0.6f, 0.95f), 0.9f);
        public static Material BossAngel => Mat(MaterialCategory.Characters, "boss_angel", new Color(0.82f, 0.64f, 0.32f), 0.4f, 0.45f, new Color(0.85f, 0.6f, 0.22f), 0.9f);

        // 敌人占位（小怪 / 精英）：偏红黑的炭化肉身与金属，配橙红发光标识
        public static Material MobHusk => Mat(MaterialCategory.Characters, "mob_husk", new Color(0.34f, 0.12f, 0.09f), 0.15f, 0.05f, new Color(0.55f, 0.14f, 0.05f), 0.45f);
        public static Material MobAsh => Mat(MaterialCategory.Characters, "mob_ash", new Color(0.30f, 0.26f, 0.24f), 0.1f, 0.05f, new Color(0.5f, 0.22f, 0.08f), 0.25f);
        public static Material EliteWarden => Mat(MaterialCategory.Characters, "elite_warden", new Color(0.15f, 0.13f, 0.14f), 0.35f, 0.55f, new Color(0.5f, 0.1f, 0.05f), 0.5f);
        public static Material ElitePriest => Mat(MaterialCategory.Characters, "elite_priest", new Color(0.36f, 0.08f, 0.06f), 0.2f, 0.05f, new Color(0.6f, 0.15f, 0.04f), 0.6f);
        public static Material EnemyAccent => Mat(MaterialCategory.Emissive, "enemy_accent", new Color(1f, 0.45f, 0.18f), 0.2f, 0f, new Color(1f, 0.42f, 0.14f), 2.0f);
        public static Material EnemyEliteAccent => Mat(MaterialCategory.Emissive, "enemy_elite_accent", new Color(1f, 0.3f, 0.18f), 0.2f, 0f, new Color(1f, 0.28f, 0.12f), 2.6f);
        public static Material EnemyRingMob => Mat(MaterialCategory.Emissive, "enemy_ring_mob", new Color(0.55f, 0.18f, 0.1f), 0.1f, 0f, new Color(0.7f, 0.2f, 0.08f), 0.9f);
        public static Material EnemyRingElite => Mat(MaterialCategory.Emissive, "enemy_ring_elite", new Color(0.9f, 0.25f, 0.15f), 0.2f, 0f, new Color(1f, 0.22f, 0.1f), 1.8f);

        /// <summary>自定义着色器材质（天空盒、熔岩、剪影、后处理）。属性全部在 setup 里显式设置，保证幂等。</summary>
        static Material ShaderMat(MaterialCategory category, string name, string shaderName, System.Action<Material> setup)
        {
            string key = "S:" + category + "/" + name;
            if (cache == null) cache = new Dictionary<string, Material>();
            if (cache.TryGetValue(key, out Material existing) && existing != null) return existing;

            Directory.CreateDirectory(Path.Combine(Application.dataPath, "_Project/Art/Materials/" + category));
            string path = AssetPaths.Material(category, name);
            Shader shader = Shader.Find(shaderName);
            if (shader == null)
            {
                Debug.LogError("[SceneDesign] 找不到着色器：" + shaderName + "（材质 " + name + "）");
                shader = Shader.Find("Standard");
            }
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (mat.shader != shader)
            {
                mat.shader = shader;
            }
            setup(mat);
            EditorUtility.SetDirty(mat);
            cache[key] = mat;
            return mat;
        }

        /// <summary>写实三向投影材质：使用程序化贴图 + 世界空间平铺，无需 UV。</summary>
        static Material Textured(MaterialCategory category, string name, string texName, float texScale, Color tint,
            float smoothness, float metallic = 0f, Color? emission = null, float emissionIntensity = 1f,
            float macroStrength = 0.35f, float wetness = 0f)
        {
            return ShaderMat(category, name, "ShengNv/LitTriplanar", m =>
            {
                Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetPaths.Texture("Generated", texName));
                if (tex == null) Debug.LogWarning("[SceneDesign] 找不到贴图：" + texName + "（材质 " + name + " 将显示为纯色）");
                m.SetTexture("_MainTex", tex);
                m.SetColor("_Color", tint);
                m.SetFloat("_TexScale", texScale);
                m.SetFloat("_Glossiness", smoothness);
                m.SetFloat("_Metallic", metallic);
                m.SetFloat("_BlendSharpness", 6f);
                m.SetFloat("_MacroScale", 0.035f);
                m.SetFloat("_MacroStrength", macroStrength);
                m.SetFloat("_Wetness", wetness);
                if (emission.HasValue) m.SetColor("_EmissionColor", emission.Value * emissionIntensity);
                else m.SetColor("_EmissionColor", Color.black);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            });
        }

        // ---------------- Hell 场景渲染（自定义着色器） ----------------
        public static Material HellSkybox => ShaderMat(MaterialCategory.Sky, "hell_sky", "ShengNv/HellSkybox", m =>
        {
            m.SetColor("_ZenithColor", new Color(0.026f, 0.005f, 0.006f));
            m.SetColor("_MidColor", new Color(0.30f, 0.028f, 0.020f));
            m.SetColor("_HorizonColor", new Color(0.90f, 0.115f, 0.032f));
            m.SetColor("_GlowColor", new Color(1.00f, 0.215f, 0.048f));
            m.SetVector("_SunDir", new Vector4(0.10f, 0.21f, 0.97f, 0f));
            m.SetColor("_SunColor", new Color(1.00f, 0.34f, 0.10f));
            m.SetFloat("_SunSize", 8.0f);
            m.SetFloat("_CloudScale", 1.05f);
            m.SetFloat("_CloudSpeed", 0.012f);
            m.SetFloat("_CloudCover", 0.34f);
            m.SetFloat("_CloudContrast", 3.2f);
            m.SetFloat("_Exposure", 1.08f);
            m.SetFloat("_MoonRadius", 0.99945f);
            m.SetColor("_MoonColor", new Color(1.00f, 0.16f, 0.05f));
        });

        public static Material HellLava => ShaderMat(MaterialCategory.Emissive, "hell_lava", "ShengNv/Lava", m =>
        {
            m.SetColor("_CrustColor", new Color(0.030f, 0.016f, 0.014f));
            m.SetColor("_LavaColor", new Color(0.95f, 0.14f, 0.025f));
            m.SetColor("_HotColor", new Color(1.00f, 0.62f, 0.20f));
            m.SetFloat("_Scale", 0.55f);
            m.SetFloat("_FlowScale", 0.42f);
            m.SetFloat("_Speed", 0.11f);
            m.SetFloat("_Glow", 1.35f);
            m.SetFloat("_EdgeFade", 0.24f);
            m.SetFloat("_CrackWidth", 0.095f);
        });

        /// <summary>墙面下淌熔岩（贴墙竖直 Quad 使用，噪声沿 -y 滚动，向上/下方向与地面熔岩相反）。</summary>
        public static Material HellWallLava => ShaderMat(MaterialCategory.Emissive, "hell_wall_lava", "ShengNv/WallLava", m =>
        {
            m.SetColor("_LavaColor", new Color(0.92f, 0.15f, 0.025f));
            m.SetColor("_HotColor", new Color(1.00f, 0.62f, 0.20f));
            m.SetFloat("_StreamCount", 2.4f);
            m.SetFloat("_FlowScale", 0.48f);
            m.SetFloat("_FlowSpeed", 0.95f);
            m.SetFloat("_Cut", 0.43f);
            m.SetFloat("_Glow", 1.35f);
            m.SetFloat("_EdgeFade", 0.18f);
            m.SetFloat("_TopFade", 0.12f);
            m.SetFloat("_BottomFade", 0.05f);
        });

        /// <summary>墙淌熔岩的内层亮核（叠在外层岩流前方，不同流股/更快流速 → 视差与厚度感）。</summary>
        public static Material HellWallLavaCore => ShaderMat(MaterialCategory.Emissive, "hell_wall_lava_core", "ShengNv/WallLava", m =>
        {
            m.SetColor("_LavaColor", new Color(1.00f, 0.34f, 0.07f));
            m.SetColor("_HotColor", new Color(1.00f, 0.78f, 0.34f));
            m.SetFloat("_StreamCount", 1.3f);
            m.SetFloat("_FlowScale", 0.36f);
            m.SetFloat("_FlowSpeed", 1.25f);
            m.SetFloat("_Cut", 0.50f);
            m.SetFloat("_Glow", 2.1f);
            m.SetFloat("_EdgeFade", 0.26f);
            m.SetFloat("_TopFade", 0.16f);
            m.SetFloat("_BottomFade", 0.08f);
        });

        public static Material HellSilhouette => ShaderMat(MaterialCategory.Environment, "hell_silhouette", "ShengNv/Silhouette", m =>
        {
            m.SetColor("_TopColor", new Color(0.060f, 0.022f, 0.020f));
            m.SetColor("_BaseColor", new Color(0.34f, 0.070f, 0.040f));
            m.SetColor("_GlowColor", new Color(1.00f, 0.30f, 0.070f));
            m.SetFloat("_GlowStrength", 0.55f);
            m.SetFloat("_HeightFalloff", 46f);
            m.SetFloat("_NoiseScale", 0.08f);
            m.SetFloat("_NoiseSpeed", 0.06f);
            m.SetFloat("_NoiseStrength", 0.3f);
        });

        public static Material HellPostFx => ShaderMat(MaterialCategory.VFX, "hell_postfx", "Hidden/ShengNv/HellPostFx", m => { });

        public static Material HellRockDark => Textured(MaterialCategory.Environment, "hell_rock_dark", "tex_rock", 0.45f, new Color(0.9f, 0.84f, 0.8f), 0.14f, 0f, null, 1f, 0.35f);
        public static Material HellGateStone => Textured(MaterialCategory.Environment, "hell_gate_stone", "tex_gate_stone", 0.3f, new Color(0.80f, 0.74f, 0.68f), 0.18f, 0f, null, 1f, 0.35f);
        public static Material HellGateTrim => Textured(MaterialCategory.Environment, "hell_gate_trim", "tex_gate_stone", 0.44f, new Color(0.95f, 0.88f, 0.8f), 0.26f, 0.05f, new Color(0.35f, 0.12f, 0.03f), 0.2f, 0.3f);
        public static Material HellGateGlow => Mat(MaterialCategory.Emissive, "hell_gate_glow", new Color(1f, 0.5f, 0.15f), 0.1f, 0f, new Color(1f, 0.34f, 0.07f), 1.9f);

        // ---------------- VFX ----------------
        public static Material FxFire => Particle("fx_fire", new Color(1.0f, 0.47f, 0.12f), true);
        public static Material FxEmbers => Particle("fx_embers", new Color(0.95f, 0.44f, 0.14f), true);
        public static Material FxAsh => Particle("fx_ash", new Color(0.72f, 0.62f, 0.54f, 0.85f), false);
        public static Material FxLightMotes => Particle("fx_light_motes", new Color(1f, 0.97f, 0.85f), true);
        public static Material FxSmoke => Particle("fx_smoke", new Color(0.42f, 0.17f, 0.14f, 0.55f), false);
        // 硫磺火：青蓝色加色粒子（与暗红场景形成冷暖对比）
        public static Material FxSulfurFlame => Particle("fx_sulfur_flame", new Color(0.34f, 0.58f, 1.0f, 1f), true);
        public static Material FxSulfurCore => Particle("fx_sulfur_core", new Color(0.72f, 0.88f, 1.0f, 1f), true);
        public static Material FxSulfurEmbers => Particle("fx_sulfur_embers", new Color(0.58f, 0.80f, 1.0f, 1f), true);
        public static Material FxSulfurSmoke => Particle("fx_sulfur_smoke", new Color(0.16f, 0.21f, 0.32f, 0.34f), false);
    }
}
