using UnityEngine;
using System.Collections.Generic;
namespace ShengNv.Rendering
{
 // Runs after the regular follow controller. All supplemental volumes are camera only.
 [DefaultExecutionOrder(1110)]
 public sealed class AshFollow:MonoBehaviour
 {
    Camera lens; Transform subject;
    float previousNear, boom;
    Vector3 previousPivot;
    static float RoomWeight(Vector3 p){
        if(p.z<150.3f||p.z>170.2f)return 0;
        return Mathf.SmoothStep(0,1,Mathf.InverseLerp(-15.7f,-18.96f,p.x));
    }
    readonly RaycastHit[] hits=new RaycastHit[64];
    readonly List<Bounds> blocks=new List<Bounds>();
    readonly List<Renderer> figures=new List<Renderer>();
    readonly List<Renderer> hidden=new List<Renderer>();
    public void Configure(Camera cam,Transform actor,Transform scenery,Transform details,List<GameObject> actors){
        if(!cam||!actor)return;
        lens=cam;subject=actor;
        previousNear=cam.nearClipPlane;
        lens.nearClipPlane=Mathf.Min(previousNear,.066f);
        foreach(var go in actors)if(go&&go.TryGetComponent<Renderer>(out var r))figures.Add(r);
        void Add(float x,float y,float z,float w,float h,float d){blocks.Add(new Bounds(new Vector3(x,y,z),new Vector3(w,h,d)));}
        foreach(Transform t in details){
            if(t.name.StartsWith("Facade ")&&!t.name.EndsWith(" 0")){
                float w=t.name.EndsWith(" 1")?2.99f:7.74f;
                Vector3 size=Vector3.Scale(t.lossyScale,new Vector3(w,2.01f,1.2f));
                if(Mathf.Abs(t.forward.x)>.5f)size=new Vector3(size.z,size.y,size.x);
                blocks.Add(new Bounds(t.TransformPoint(new Vector3(0,4.23f,-.56f)),size));
            }
            if(t.name=="Vigil lanterns"){
                blocks.Add(new Bounds(t.position-Vector3.up*.734f,new Vector3(.80f,1.31f,.80f)));
                var dimensions=t.GetComponent<MeshRenderer>().bounds.size;
                blocks.Add(new Bounds(t.position+Vector3.up*.78f,new Vector3(dimensions.x,2.1f,dimensions.z)));
            }
            if(t.name.StartsWith("Prop_")||t.name=="Execution dais"||t.name=="Votive"||t.name=="Lances"||t.name=="Standard"||t.name=="Chapter door"||t.name=="Choir coals"||t.name=="The witness"||t.name=="Lava road shrine"||t.name.StartsWith("Channel ")){
                var r=t.GetComponentInChildren<MeshRenderer>();if(r){
                    var box=r.bounds;
                    // The apron around the pyre is only shin high and already has physics.
                    if(t.name=="Execution dais")box.size=new Vector3(1.71f,box.size.y,1.71f);
                    blocks.Add(box);
                }
            }
        }
        foreach(Transform t in scenery){
            if(t.name.StartsWith("Prop_HellBrazier"))blocks.Add(new Bounds(t.position+Vector3.up*.92f,new Vector3(1.34f,1.87f,1.34f)));
        }
        foreach(var t in scenery.GetComponentsInChildren<Transform>()){
            if(t.name=="Geometry_Body"&&t.TryGetComponent<Renderer>(out var r)){
                var b=r.bounds;
                b.Expand(b.size.x<b.size.z?new Vector3(1.45f,.34f,.16f):new Vector3(.16f,.34f,1.45f));
                blocks.Add(b);
            }
        }
        foreach(int s in new[]{-1,1}){
            foreach(float z in new[]{152,162,172,182})Add(s*16.2f,7.88f,z,1.95f,15.77f,1.95f);
            for(int j=0;j<5;j++)Add(s*17.03f,4.2f,HellAshlightV3.ShaftZ(s,j),1.45f,8.4f,1.45f);
            foreach(float z in new[]{140.86f,143.04f,145.22f})Add(7.48f*s,2.7f,z,1.11f,5.4f,1.11f);
            Add(2.42f*s,2.1f,138.9f,1,4.2f,1.56f);
            Add(2.15f*s,2.45f,184.95f,1.19f,4.9f,1.01f);
            Add(6.51f*s,7.8f,146.48f,1.6f,15.6f,1.6f);
            Add(4.62f*s,3.55f,29,1.08f,7.1f,1.12f);
            Add(33+4.62f*s,3.97f,80,1.08f,6.1f,1.12f);
            Add(-33+4.62f*s,3.97f,98,1.08f,6.1f,1.12f);
            Add(20,5,93+4.62f*s,1.1f,6.3f,1.1f);
            Add(9.6f*s,1.36f,185.44f,13.43f,2.72f,.59f);
        }
        Add(0,2.4f,185.138f,3.4f,4.8f,.31f);
        Add(0,1.72f,184.95f,1.18f,1.18f,.61f);
        Add(0,6.65f,183.61f,5.5f,2.16f,4.02f);
        Add(0,5.05f,138.75f,4.72f,2.37f,1.12f);
        Add(0,8.12f,189.12f,7.22f,.33f,6.83f);
        Add(-18,10,155,.6f,12,2.02f);Add(-18,10,166,.6f,12,2.02f);
        Add(-18.9f,3.5f,4,2.55f,7,4.37f);
        Add(-20.5f,1.11f,166,.99f,.64f,.69f);
        Add(-21.61f,1.51f,157,2.46f,.40f,.87f);
        Add(-22.04f,.59f,167.5f,1.238f,1.18f,2.2f);
        Add(-7,1.69f,183,3.55f,1.34f,1.61f);
        foreach(float z in new[]{155f,166f})foreach(int s in new[]{-1,1})
            Add(-17.54f,1.99f,z+1.31f*s,.48f,3.97f,.46f);
        foreach(int s in new[]{-1,1}){
            Add(17.16f*s,3f,s>0?158f:159.5f,1.14f,6f,2.04f);
            Add(6.32f*s,2.82f,139.26f,3.4f,5.64f,.95f);
            Add(s*5.58f,3.96f,22.58f,1.63f,7.92f,1.46f);
        }
    }
    void Reveal(){
        foreach(var r in hidden)if(r)r.forceRenderingOff=false;
        hidden.Clear();
    }
    void OnDisable(){Reveal();if(lens)lens.nearClipPlane=previousNear;}
    void LateUpdate(){
        if(!subject||!lens||!lens.enabled)return;
        Resolve();
    }
    public void Resolve(){
        Reveal();
        var t=lens.transform;
        var pivot=subject.position+Vector3.up*1.5f;
        Vector3 offset=t.position-pivot;
        float length=offset.magnitude;if(length<.0001f)return;
        Vector3 dir=offset/length;
        float half=lens.nearClipPlane*Mathf.Tan(lens.fieldOfView*Mathf.Deg2Rad*.5f);
        float radius=Mathf.Sqrt(half*half*(1+lens.aspect*lens.aspect)+lens.nearClipPlane*lens.nearClipPlane)+.045f;
        float limit=length;
        // An open doorway used to let the boom reach back into the nave.
        // Pull the camera through the opening with the player, keeping the desk visible.
        float room=RoomWeight(subject.position);
        if(room>0){
            float roomLength=2.15f;
            if(dir.x>.04f)roomLength=Mathf.Min(roomLength,Mathf.Max(.69f,(-18.38f-pivot.x)/dir.x));
            limit=Mathf.Lerp(length,roomLength,room);
        }
        int n=Physics.SphereCastNonAlloc(pivot,radius,dir,hits,length,~0,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++){
            var hit=hits[i];if(hit.transform==subject||hit.transform.IsChildOf(subject))continue;
            limit=Mathf.Min(limit,hit.distance-.059f);
        }
        var ray=new Ray(pivot,dir);
        for(int i=0;i<blocks.Count;i++){
            var b=blocks[i];if(b.SqrDistance(pivot)>(limit+radius)*(limit+radius))continue;
            b.Expand(radius*2);
            if(b.Contains(pivot)){
                if(Vector3.Dot(dir,b.center-pivot)>0)limit=Mathf.Min(limit,.17f);
            }else if(b.IntersectRay(ray,out float d))limit=Mathf.Min(limit,d-.043f);
        }
        limit=Mathf.Clamp(limit,.077f,length);
        // Obstructions contract instantly. The return is damped and independent of frame rate.
        if(boom<=0||limit<boom||(pivot-previousPivot).sqrMagnitude>9)boom=limit;
        else boom=Mathf.Lerp(boom,limit,1-Mathf.Exp(-7.3f*Time.unscaledDeltaTime));
        previousPivot=pivot;
        t.position=pivot+dir*boom;
        for(int i=0;i<figures.Count;i++){
            var r=figures[i];if(!r||!r.enabled||r.forceRenderingOff||!r.gameObject.activeInHierarchy)continue;
            var b=r.bounds;
            if(b.SqrDistance(t.position)>1.55f)continue;
            b.Expand(radius*2);
            if(b.Contains(t.position)||b.IntersectRay(new Ray(t.position,-dir),out float near)&&near<Mathf.Min(.58f,boom*.53f)){
                hidden.Add(r);r.forceRenderingOff=true;
            }
        }
    }
 }
}