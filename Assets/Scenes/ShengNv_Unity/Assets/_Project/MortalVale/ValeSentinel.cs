using UnityEngine;

namespace ShengNv {
    // Movement stays on the terrain, inside the clearing assigned in the scene.
    [RequireComponent(typeof(CombatStats),typeof(CapsuleCollider))]
    public sealed class ValeSentinel : EnemyController {
        public bool hound;
        public float tether=11;
        public Transform body, weapon;
        public Transform[] feet;
        float stride,deadTime;
        bool returning,walking;
        Quaternion weaponRest;
        protected override void Awake(){
            base.Awake();
            if(weapon)weaponRest=weapon.localRotation;
        }
        protected override void Update(){
            walking=false;
            base.Update();
            if(!IsAlive){
                deadTime+=Time.deltaTime;
                body.localRotation=Quaternion.Euler(0,0,Mathf.SmoothStep(0,88,deadTime*2.7f));
                if(deadTime>1.3f)gameObject.SetActive(false);
                return;
            }
            float dt=Time.deltaTime;
            if(walking)stride+=dt*(hound?12f:7f);
            float walk=walking?Mathf.Sin(stride):0;
            float wind=IsAttackWindingUp?1f:0;
            body.localPosition=Vector3.up*(Mathf.Abs(walk)*.044f+.008f*Mathf.Sin(2.7f*Time.time+homePosition.z))
                +Vector3.forward*(wind*-.09f);
            for(int i=0;i<feet.Length;i++){
                float angle=walk*(i==0||i==3?1:-1)*(hound?29:19);
                feet[i].localRotation=Quaternion.Slerp(feet[i].localRotation,Quaternion.Euler(angle,0,0),dt*25);
            }
            if(weapon)weapon.localRotation=Quaternion.Slerp(weapon.localRotation,
                weaponRest*Quaternion.Euler(hound?wind*-24:wind*-47,0,0),dt*(wind>0?10:29));
        }
        protected override void UpdateAI(){
            EnsurePlayerTarget();
            if(!player)return;
            if(HorizontalDistance(transform.position,homePosition)>tether ||
               (IsAggro && HorizontalDistance(transform.position,player.position)>disengageRange)){
                ClearAggro();returning=true;
            }
            if(returning){
                if(HorizontalDistance(transform.position,homePosition)<.18f){
                    returning=false;transform.rotation=homeRotation;
                }else Step(homePosition);
                return;
            }
            if(!IsAggro && Physics.Linecast(transform.position+Vector3.up*.83f,player.position+Vector3.up*.86f,
                out var hit,~0,QueryTriggerInteraction.Ignore) && !hit.transform.IsChildOf(player))return;
            base.UpdateAI();
        }
        protected override void MoveTo(Transform target){Step(target.position);}
        void Step(Vector3 target){
            Vector3 delta=target-transform.position;delta.y=0;
            if(delta.sqrMagnitude<.0001f)return;
            Vector3 dir=delta.normalized;
            float length=Mathf.Min(delta.magnitude,moveSpeed*Time.deltaTime);
            var next=transform.position+dir*length;
            if(!Physics.Raycast(next+Vector3.up*.75f,Vector3.down,out var ground,1.5f,~0,QueryTriggerInteraction.Ignore)
               ||ground.normal.y<.69f || Mathf.Abs(ground.point.y-transform.position.y)>.24f)return;
            transform.position=ground.point;
            transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(dir),Time.deltaTime*420);
            walking=true;
        }
    }
}
