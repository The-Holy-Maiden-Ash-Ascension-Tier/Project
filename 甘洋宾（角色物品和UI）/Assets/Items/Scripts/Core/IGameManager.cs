namespace ShengNv.Items
{
    /// <summary>
    /// 子管理器统一契约，由根管理器 GameManager 按顺序 Init、逆序 Shutdown。
    /// 子管理器之间不互相 new，需要别人时通过 GameManager 的字段取（Config / Items / Inventory / Equipment / Character / UI）。
    /// </summary>
    public interface IGameManager
    {
        void Init(GameManager root);
        void Shutdown();
    }
}
