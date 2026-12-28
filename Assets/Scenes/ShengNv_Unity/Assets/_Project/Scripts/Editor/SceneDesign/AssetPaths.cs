namespace ShengNv.EditorTools
{
    public enum MaterialCategory
    {
        Environment,
        Emissive,
        Characters,
        VFX,
        Sky
    }

    /// <summary>
    /// 资源路径唯一入口：目录约定与命名规则集中在此，生成器里不再散落字符串路径。
    /// 约定：
    ///   Art/Materials/{Category}/{name}.mat
    ///   Prefabs/{Category}/{name}.prefab
    ///   Data/Levels/Level_{name}.asset、Data/Atmosphere/Atmo_{name}.asset、Data/Interactables/Item_{id}.asset
    ///   Scenes/{sceneName}.unity
    /// </summary>
    public static class AssetPaths
    {
        public const string Root = "Assets/_Project";
        public const string ArtRoot = Root + "/Art";
        public const string MaterialsRoot = ArtRoot + "/Materials";
        public const string PrefabsRoot = Root + "/Prefabs";
        public const string DataRoot = Root + "/Data";
        public const string ScenesRoot = Root + "/Scenes";
        public const string AudioRoot = Root + "/Audio";

        // 角色模型（黑圣女 v1.0，邓云飞制作，CC BY-NC 4.0；由 UniVRM 导入，面朝 +Z，身高约 1.81m）
        public const string SaintModelRoot = ArtRoot + "/Models/Saint";
        public const string SaintCharacterVrm = SaintModelRoot + "/黑圣女_带眨眼.vrm";

        // Prefab 分类
        public const string CatCharacters = "Characters";
        public const string CatEnemies = "Enemies";
        public const string CatUI = "UI";
        public const string CatVFX = "VFX";
        public const string CatInteractables = "Interactables";
        public const string CatPortals = "Portals";
        public const string CatBurningGround = "Modules/BurningGround";
        public const string CatResidential = "Modules/Residential";
        public const string CatOldChurch = "Modules/OldChurch";
        public const string CatNewCathedral = "Modules/NewCathedral";
        public const string CatOrphanage = "Modules/Orphanage";
        public const string CatCelestial = "Modules/Celestial";
        public const string CatHell = "Modules/Hell";
        public const string CatMortal = "Modules/Mortal";

        public static string Scene(string sceneName)
        {
            return ScenesRoot + "/" + sceneName + ".unity";
        }

        public static string Material(MaterialCategory category, string name)
        {
            return MaterialsRoot + "/" + category + "/" + name + ".mat";
        }

        public static string Texture(string category, string name)
        {
            return ArtRoot + "/Textures/" + category + "/" + name + ".png";
        }

        public static string Prefab(string category, string name)
        {
            return PrefabsRoot + "/" + category + "/" + name + ".prefab";
        }

        public static string InteractableDef(string id)
        {
            return DataRoot + "/Interactables/Item_" + id + ".asset";
        }

        public static string LevelDef(string levelName)
        {
            return DataRoot + "/Levels/Level_" + levelName + ".asset";
        }

        public static string AtmosphereDef(string atmoName)
        {
            return DataRoot + "/Atmosphere/Atmo_" + atmoName + ".asset";
        }
    }
}
