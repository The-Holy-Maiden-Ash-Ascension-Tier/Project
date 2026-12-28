using UnityEngine;
using ShengNv.Core;

namespace ShengNv.Interaction
{
    // 双印门的可视反馈与补领点。传送条件仍由 PortalTrigger 在触发当帧核对。
    [DefaultExecutionOrder(-100)]
    [RequireComponent(typeof(PortalTrigger))]
    public sealed class MortalSealGate : MonoBehaviour
    {
        public GameObject hellGlyph, heavenGlyph, passage, lostSeal, bishop, saint;
        PortalTrigger portal;
        Transform player;
        bool ready;
        void OnEnable()
        {
            portal = GetComponent<PortalTrigger>();
            GameSession.OnFlagSet += Refresh;
            Refresh(null);
        }
        void Start() => Refresh(null);
        void OnDisable() => GameSession.OnFlagSet -= Refresh;
        void Refresh(string changed)
        {
            bool hell = GameSession.HasFlag(FlagIds.SealHell);
            bool heaven = GameSession.HasFlag(FlagIds.SealHeaven);
            bool guardian = GameSession.HasFlag(FlagIds.BossGuardian);
            bool bishopDone = GameSession.HasFlag(FlagIds.BossBishop);
            bool saintDone = GameSession.HasFlag(FlagIds.BossSaint);
            if (bishopDone && bishop) bishop.SetActive(false);
            if (saintDone && saint) saint.SetActive(false);
            if (lostSeal) lostSeal.SetActive(guardian && !hell);
            if (hellGlyph) hellGlyph.SetActive(hell);
            if (heavenGlyph) heavenGlyph.SetActive(heaven);
            if (passage) passage.SetActive(hell && heaven);
            if (!ready && hell && heaven && changed != null)
                Hud.Toast("双印共鸣 · 走入金光，前往天界", 4f);
            ready = hell && heaven;
            portal.lockedHint = !heaven && !bishopDone ? "先在中殿与主教交谈 [E]" :
                !heaven && !saintDone ? "靠近圣女，按 E 完成对话" :
                !heaven ? "在左侧祭坛按 E 拾取天界印" :
                !guardian ? "缺少地狱印，需先通过地狱的守火者" :
                "地狱印遗落在右侧石台，按 E 补领";
        }
        void Update()
        {
            if (!player) {
                var go = GameObject.FindGameObjectWithTag("Player");
                if (!go) return;
                player = go.transform;
            }
            Vector3 p = player.position - transform.position;
            if (Mathf.Abs(p.x) < 4.5f && p.z > -5.2f && p.z < 1.5f)
                Hud.SetPrompt(ready ? "双印已齐 · 走入门中央前往天界" : portal.lockedHint);
        }
    }
}
