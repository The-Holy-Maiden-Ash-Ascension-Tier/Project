using UnityEngine;
using ShengNv.Core;
using ShengNv.UI;

namespace ShengNv {
    [DefaultExecutionOrder(-200)]
    public sealed class ValeJourney : MonoBehaviour {
        public Transform traveler;
        public GameHud hud;
        public Transform start;
        int last=-1;
        static readonly string[] Area={"旧教堂遗址","封锁哨","焚村荒径","枯溪谷","灰松坡","居民区","火刑场","济贫孤儿院","朝圣道","新大教堂"};
        static readonly string[] Hint={
            "穿过残破的玫瑰窗下方，去往教堂外",
            "沿旧路离开封锁哨，留意新教会的守卫",
            "沿石灯走向断墙，防备荒野中的猎犬",
            "循车辙穿过枯溪，寻找北面的村镇",
            "沿石灯前行，穿过村口的拱门",
            "听取居民证言，搜寻物资，再去火刑场",
            "绕过火刑柱，从北口前往新大教堂",
            "与修士交谈，查看寝室与救济簿",
            "西侧是孤儿院，向北通往新大教堂",
            "穿过中殿，前往祭坛"
        };
        void Start(){
            // The original church checkpoint and the legacy fallback used (0, .1, 8).
            if(GameSession.HasSpawnOverride && Mathf.Abs(GameSession.SpawnPosition.x)<.1f &&
                Mathf.Abs(GameSession.SpawnPosition.z-8)<.2f)GameSession.SetSpawn(start.position,0);
        }
        void Update(){
            if(!traveler||!hud)return;
            var p=traveler.position;
            int zone=p.z< -175?0:p.z< -151?1:p.z< -91?2:p.z< -33?3:p.z<40?4:
                p.z<144?5:p.z<177.9f?6:p.z<199&&p.x< -11.5f?7:p.z<217?8:9;
            if(last==zone)return;
            last=zone;
            hud.areaTitle="人间 · "+Area[zone];
            hud.areaSubtitle=Hint[zone];
        }
    }
}
