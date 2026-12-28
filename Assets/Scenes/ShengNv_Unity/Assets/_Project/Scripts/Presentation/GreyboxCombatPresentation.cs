using UnityEngine;

namespace ShengNv
{
    /// <summary>
    /// 成员 D 的 ICombatPresentation 接口之日志占位：把攻击/受击/技能/死亡/旗帜姿态的时机
    /// 留在同一接口上，正式动画/特效只替换实现，不用动战斗判定。
    /// </summary>
    public class GreyboxCombatPresentation : ICombatPresentation
    {
        public bool logToConsole = true;
        public bool BannerInFront { get; private set; }

        public void PlayAttack(AttackId id, int comboIndex)
        {
            Log("PlayAttack " + id + " combo=" + comboIndex);
        }

        public void PlaySkill(AttackId id)
        {
            BannerInFront = true;
            Log("PlaySkill " + id);
        }

        public void PlayDodge()
        {
            Log("PlayDodge（翻滚无敌帧占位）");
        }

        public void PlayHit(AttackId id, Vector3 hitPoint)
        {
            Log("PlayHit from " + id + " at " + hitPoint);
        }

        public void PlayDeath()
        {
            Log("PlayDeath");
        }

        public void SetBannerStance(bool inFront)
        {
            if (BannerInFront == inFront) return;
            BannerInFront = inFront;
            Log("SetBannerStance " + (inFront ? "身前" : "背后"));
        }

        public void SpawnVfx(AttackId id, Vector3 point, Quaternion rotation)
        {
            Log("SpawnVfx " + id + " at " + point);
        }

        private void Log(string message)
        {
            if (logToConsole) Debug.Log("[Combat占位] " + message);
        }
    }
}
