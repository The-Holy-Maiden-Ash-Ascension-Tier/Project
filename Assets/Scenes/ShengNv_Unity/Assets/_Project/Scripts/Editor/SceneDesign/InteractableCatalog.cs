using System.Collections.Generic;
using UnityEngine;
using ShengNv.Core;
using ShengNv.Data;

namespace ShengNv.EditorTools
{
    public enum InteractableVisual
    {
        Cube,
        Disc,
        Character
    }

    /// <summary>交互实体的生成规格：内容（Def）+ 外观（Prefab 参数）的单一数据表。</summary>
    public class InteractableSpec
    {
        public string prefabName;
        public string id;
        public string displayName;
        public InteractableKind kind;
        public string[] lines;
        public string requiredFlag = "";
        public string setFlag = "";
        public float radius = 3.2f;
        public InteractableVisual visual = InteractableVisual.Cube;
        public Material bodyMat;
        public float size = 0.4f;
        public bool glow;
        public bool angelParts;
    }

    /// <summary>
    /// 全部可交互实体目录：DataAssetBuilder 用它生成 InteractableDef 资产，
    /// ElementPrefabBuilder 用它生成对应的视觉 Prefab，关卡装配器只按 Prefab 名摆放。
    /// </summary>
    public static class InteractableCatalog
    {
        public static List<InteractableSpec> All()
        {
            return new List<InteractableSpec>
            {
                // ---------------- 地狱 ----------------
                new InteractableSpec
                {
                    prefabName = "Item_burn_verdict", id = "burn_verdict", displayName = "烧焦的判决书残页",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.4f
                },
                new InteractableSpec
                {
                    prefabName = "NPC_soul", id = "npc_soul", displayName = "锁链里的亡魂",
                    kind = InteractableKind.NPC, visual = InteractableVisual.Character, bodyMat = MaterialLibrary.NpcGhost, size = 1.7f, radius = 4f, glow = true,
                    lines = new[]
                    {
                        "亡魂：你每次从火里醒来，火就重烧一次。",
                        "亡魂：锁住我的不是这些铁链，是那场没烧完的火。",
                        "亡魂：他一直在数日子，说什么还差三天……你往教堂去，就能看见他。"
                    }
                },
                new InteractableSpec
                {
                    prefabName = "Item_keeper_journal", id = "keeper_journal", displayName = "守火者手记",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.3f
                },
                new InteractableSpec
                {
                    prefabName = "Boss_guardian", id = "boss_guardian", displayName = "守火者（灰盒占位）",
                    kind = InteractableKind.BossPlaceholder, visual = InteractableVisual.Character, bodyMat = MaterialLibrary.BossGuardian, size = 2.3f, radius = 5.5f, glow = true,
                    setFlag = FlagIds.BossGuardian,
                    lines = new[]
                    {
                        "[灰盒占位] 守火者：主教说了，只要火不灭，天国就会来接我。",
                        "[灰盒占位] 守火者：还差三天……主在看着我。",
                        "（按 E 模拟击败守火者：假阶梯前的传送门开启，掉落手令与地狱印）"
                    }
                },
                new InteractableSpec
                {
                    prefabName = "Item_writ_guardian", id = "writ_guardian", displayName = "主教给守火者的手令",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.4f,
                    requiredFlag = FlagIds.BossGuardian
                },
                new InteractableSpec
                {
                    prefabName = "Item_seal_hell", id = "seal_hell", displayName = "地狱印",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Disc, bodyMat = MaterialLibrary.SealDark, size = 0.55f,
                    requiredFlag = FlagIds.BossGuardian, setFlag = FlagIds.SealHell
                },

                // ---------------- 人间 ----------------
                new InteractableSpec
                {
                    prefabName = "NPC_baker", id = "npc_baker", displayName = "面包店老板娘",
                    kind = InteractableKind.NPC, visual = InteractableVisual.Character, bodyMat = MaterialLibrary.NpcMortal, size = 1.7f, radius = 4f, glow = true,
                    lines = new[]
                    {
                        "老板娘：姑娘，你站那儿，我还以为是画里的人走出来了。",
                        "老板娘：……你这头发。我屋里藏着一幅旧画，画上的人也是这样一头白发。",
                        "老板娘：后窗那筐面包，我每天都会留一份。教会说她是魔女，可这条街的人，还叫她圣女。"
                    }
                },
                new InteractableSpec
                {
                    prefabName = "NPC_flagmaker", id = "npc_flagmaker", displayName = "老旗匠",
                    kind = InteractableKind.NPC, visual = InteractableVisual.Character, bodyMat = MaterialLibrary.NpcMortal, size = 1.7f, radius = 4f, glow = true,
                    lines = new[]
                    {
                        "老旗匠：等等。你手里那面旗……让我看看。",
                        "老旗匠：这针脚是我当年的手艺。旗角缺的那一块，是后来被人剪走的。",
                        "老旗匠：教会给新圣女换了新旗，可这面旧的，我一直没舍得烧。后屋旧箱子里还有半面。"
                    }
                },
                new InteractableSpec
                {
                    prefabName = "NPC_clerk", id = "npc_clerk", displayName = "中老年书记官",
                    kind = InteractableKind.NPC, visual = InteractableVisual.Character, bodyMat = MaterialLibrary.NpcClerk, size = 1.75f, radius = 4f, glow = true,
                    lines = new[]
                    {
                        "书记官：你看得懂旧历？……这条街上没几个人还认得这个。",
                        "书记官：我年轻时替教会抄过圣女案的卷宗。有些供词，不是她说的，是我们写上去的。",
                        "书记官：案子结了，我也被下放到了这里。去架子深处找《封圣仪式残卷》，还有我抄过的那份假认罪书。"
                    }
                },
                new InteractableSpec
                {
                    prefabName = "NPC_monk", id = "npc_monk", displayName = "孤儿院修士",
                    kind = InteractableKind.NPC, visual = InteractableVisual.Character, bodyMat = MaterialLibrary.NpcMortal, size = 1.75f, radius = 4.5f, glow = true,
                    lines = new[]
                    {
                        "修士：别乱叫。圣女不会拿这种旗。",
                        "修士：……孩子们不懂事，看到白发就想起画上的圣女。",
                        "修士：我远远见过圣女被押上火刑柱，亲眼见火点起来。我只能继续信教会——不然后面这些孩子，谁来管？"
                    }
                },
                new InteractableSpec
                {
                    prefabName = "Item_broken_statue", id = "broken_statue", displayName = "残破的圣女像",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.4f
                },
                new InteractableSpec
                {
                    prefabName = "Item_old_flag", id = "old_flag", displayName = "旧旗",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.4f
                },
                new InteractableSpec
                {
                    prefabName = "Item_consecration_scroll", id = "consecration_scroll", displayName = "封圣仪式残卷",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.35f
                },
                new InteractableSpec
                {
                    prefabName = "Item_forged_confession", id = "forged_confession", displayName = "被篡改的供词",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.3f
                },
                new InteractableSpec
                {
                    prefabName = "Item_bishop_seal_order", id = "bishop_seal_order", displayName = "主教封存令",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.3f
                },
                new InteractableSpec
                {
                    prefabName = "Item_prayer_tablet", id = "prayer_tablet", displayName = "半截祈祷木牌",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.35f
                },
                new InteractableSpec
                {
                    prefabName = "Boss_bishop", id = "boss_bishop", displayName = "主教（灰盒占位）",
                    kind = InteractableKind.BossPlaceholder, visual = InteractableVisual.Character, bodyMat = MaterialLibrary.BossBishop, size = 2.1f, radius = 5.5f, glow = true,
                    setFlag = FlagIds.BossBishop,
                    lines = new[]
                    {
                        "[灰盒占位] 主教：门一旦开了，教会还剩下什么？",
                        "[灰盒占位] 主教：主从不回答。但人们需要一个声音，总得有人替祂回答。",
                        "（按 E 模拟击败主教：圣女？登场，进入第二阶段）"
                    }
                },
                new InteractableSpec
                {
                    prefabName = "Boss_saint", id = "boss_saint", displayName = "圣女？（灰盒占位）",
                    kind = InteractableKind.BossPlaceholder, visual = InteractableVisual.Character, bodyMat = MaterialLibrary.BossSaint, size = 2.0f, radius = 5.5f, glow = true,
                    requiredFlag = FlagIds.BossBishop, setFlag = FlagIds.BossSaint,
                    lines = new[]
                    {
                        "[灰盒占位] 圣女？：……这、这都是主的意愿。",
                        "[灰盒占位] 圣女？：主在试我。我会守住这里。",
                        "（按 E 模拟击败圣女？：主教道出实情后死亡，天界印出现）"
                    }
                },
                new InteractableSpec
                {
                    prefabName = "Item_seal_heaven", id = "seal_heaven", displayName = "天界印",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Disc, bodyMat = MaterialLibrary.SealLight, size = 0.6f,
                    requiredFlag = FlagIds.BossSaint, setFlag = FlagIds.SealHeaven
                },
                new InteractableSpec
                {
                    prefabName = "Item_saint_ashes", id = "saint_ashes", displayName = "圣女遗灰",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.35f
                },
                new InteractableSpec
                {
                    prefabName = "Item_ash_price_list", id = "ash_price_list", displayName = "圣女遗灰价目单",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.3f
                },

                // ---------------- 天界 ----------------
                new InteractableSpec
                {
                    prefabName = "Item_blank_prayer", id = "blank_prayer", displayName = "空白祷词页",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.35f
                },
                new InteractableSpec
                {
                    prefabName = "Item_broken_scale_needle", id = "broken_scale_needle", displayName = "折断的天平指针",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.35f
                },
                new InteractableSpec
                {
                    prefabName = "Item_angel_roster", id = "angel_roster", displayName = "天使名录残页",
                    kind = InteractableKind.Pickup, visual = InteractableVisual.Cube, bodyMat = MaterialLibrary.PickupGlow, size = 0.35f
                },
                new InteractableSpec
                {
                    prefabName = "Boss_angel", id = "boss_angel", displayName = "审判天使（神体·灰盒占位）",
                    kind = InteractableKind.BossPlaceholder, visual = InteractableVisual.Character, bodyMat = MaterialLibrary.BossAngel, size = 2.6f, radius = 6f, glow = true,
                    setFlag = FlagIds.BossAngel, angelParts = true,
                    lines = new[]
                    {
                        "[灰盒占位] 审判天使：……（主没有回应。）",
                        "[灰盒占位] 审判天使：审判由我代行。",
                        "（按 E 模拟击败审判天使：开放最终选择——焚天 / 止火）"
                    }
                },
                new InteractableSpec
                {
                    prefabName = "Choice_burn", id = "ending_burn", displayName = "焚天",
                    kind = InteractableKind.FinalChoice, visual = InteractableVisual.Character, bodyMat = MaterialLibrary.ChoiceBurn, size = 1.5f, radius = 4f, glow = true,
                    requiredFlag = FlagIds.BossAngel, setFlag = FlagIds.EndingBurn,
                    lines = new[]
                    {
                        "【焚天】你抬手，火焰自脚下蔓延。天界在火里卷曲，火顺着两界的联系倒灌人间。\n复仇完成了——但循环没有结束。"
                    }
                },
                new InteractableSpec
                {
                    prefabName = "Choice_stop", id = "ending_stop", displayName = "止火",
                    kind = InteractableKind.FinalChoice, visual = InteractableVisual.Character, bodyMat = MaterialLibrary.ChoiceStop, size = 1.5f, radius = 4f, glow = true,
                    requiredFlag = FlagIds.BossAngel, setFlag = FlagIds.EndingStop,
                    lines = new[]
                    {
                        "【止火】你放下手。火焰熄灭，循环到此为止。\n你没有原谅谁，只是不再让火继续烧下去。"
                    }
                },
            };
        }
    }
}
