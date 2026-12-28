using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShengNv.Rendering
{
    // Scene-local, reversible visual dressing. No colliders, navigation or gameplay changes.
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed partial class HellAshlightV3 : MonoBehaviour
    {
        [Header("Existing environment materials")]
        public Material stone, trim, darkStone;
        public Shader volumeShader, flameShader;
        public bool architecture = true, shafts = true, flame = true;
        [Range(0.25f, 2f)] public float beamStrength = 1.0f;
        GameObject generated;
        [Header("Wet courtyard")]
        public bool planarReflections = true;
        [Range(384, 1280)] public int mirrorWidth = 720;
        Camera mirror;
        RenderTexture gamePool, scenePool;
        bool drawingReflection;
        static readonly int Valid = Shader.PropertyToID("_AshValid");
        static readonly int MirrorTex = Shader.PropertyToID("_AshMirror");
        static readonly int MirrorVP = Shader.PropertyToID("_AshVP");
        static readonly int FloorY = Shader.PropertyToID("_AshPlane");
        readonly List<Mesh> meshes = new List<Mesh>();
        readonly List<Material> materials = new List<Material>();

        // Scope the runtime budget to this scene. Restore the user's quality preset on exit.
        bool budgetActive;
        float oldShadowRange, oldLod;
        int oldCascades, oldLights, preset;
        void EnterBudget()
        {
            if(!Application.isPlaying || budgetActive) return;
            preset=QualitySettings.GetQualityLevel();
            oldShadowRange=QualitySettings.shadowDistance;
            oldCascades=QualitySettings.shadowCascades;
            oldLights=QualitySettings.pixelLightCount;
            oldLod=QualitySettings.lodBias;
            QualitySettings.shadowDistance=Mathf.Min(37f,oldShadowRange);
            QualitySettings.shadowCascades=Mathf.Min(2,oldCascades);
            QualitySettings.pixelLightCount=Mathf.Min(2,oldLights);
            QualitySettings.lodBias=Mathf.Min(1.13f,oldLod);
            budgetActive=true;
        }
        void LeaveBudget()
        {
            if(!budgetActive)return;
            budgetActive=false;
            if(preset!=QualitySettings.GetQualityLevel())return;
            QualitySettings.shadowDistance=oldShadowRange;
            QualitySettings.shadowCascades=oldCascades;
            QualitySettings.pixelLightCount=oldLights;
            QualitySettings.lodBias=oldLod;
        }
        struct MirrorFrame
        {
            public float time,plane;
            public Matrix4x4 vp;
            public Vector3 eye;
            public Quaternion rotation;
            public bool valid;
        }
        MirrorFrame gameFrame, sceneFrame;

        // Static set dressing only. Never cull the player, enemies, interactive objects or skyline.
        struct DetailRange
        {
            public Renderer renderer;
            public Vector3 position;
            public float reach;
            public bool hidden;
        }
        readonly List<DetailRange> staticDetails=new List<DetailRange>();
        readonly List<Light> localTorches=new List<Light>();
        readonly List<Light> sleepingTorches=new List<Light>();
        Vector3 lastEye;
        bool haveEye;
        void IndexDressing()
        {
            if(!Application.isPlaying) return;
            foreach(var root in gameObject.scene.GetRootGameObjects()){
                if(root==generated)continue;
                foreach(var t in root.GetComponentsInChildren<Transform>(false)){
                    string id=t.name;
                    if(id.StartsWith("L_") && t.TryGetComponent<Light>(out var lamp) && lamp.enabled && lamp.type==LightType.Point)
                        localTorches.Add(lamp);
                    bool prop=id.StartsWith("Prop_")||id.StartsWith("LavaCluster_")||id=="FX_Smoke";
                    bool building=id=="OldChurch_Complete"||id=="OldChurch_GothicCrown"||id=="Street_Hell"||id=="Gate_Hell";
                    if(!prop && !building)continue;
                    foreach(var r in t.GetComponentsInChildren<Renderer>(false)){
                        if(r.forceRenderingOff || !r.enabled || !(r is MeshRenderer || r is ParticleSystemRenderer))continue;
                        var b=r.bounds;
                        float length=Mathf.Max(b.size.x,Mathf.Max(b.size.y,b.size.z));
                        if(building && length>=8f)continue;
                        float reach=prop? (id=="Prop_LavaFall"?60f:44f):Mathf.Clamp(36f+7*length,45f,89f);
                        staticDetails.Add(new DetailRange{renderer=r,position=prop?t.position:b.center,reach=reach});
                    }
                }
            }
        }
        void BudgetDetails(Vector3 eye)
        {
            if(haveEye && (lastEye-eye).sqrMagnitude<2.25f)return;
            haveEye=true;lastEye=eye;
            for(int i=0;i<staticDetails.Count;i++){
                var d=staticDetails[i];
                float limit=d.reach+(d.hidden?0:4f);
                bool hide=(eye-d.position).sqrMagnitude>limit*limit;
                if(hide==d.hidden||!d.renderer)continue;
                d.renderer.forceRenderingOff=hide; d.hidden=hide; staticDetails[i]=d;
            }
            foreach(var l in localTorches){
                if(!l)continue;
                float limit=38f+l.range;
                float distance=(l.transform.position-eye).sqrMagnitude;
                if(l.enabled && distance>(limit+5)*(limit+5)){
                    l.enabled=false;sleepingTorches.Add(l);
                }else if(!l.enabled && distance<limit*limit && sleepingTorches.Remove(l))l.enabled=true;
            }
        }
        void ClearBudgetDetails()
        {
            foreach(var d in staticDetails)if(d.hidden&&d.renderer)d.renderer.forceRenderingOff=false;
            foreach(var l in sleepingTorches)if(l)l.enabled=true;
            sleepingTorches.Clear();localTorches.Clear();staticDetails.Clear();haveEye=false;
        }
        void OnEnable()
        {
            if (!gameObject.scene.IsValid()) return;
            EnterBudget(); Camera.onPreCull += PrepareCamera;
            Build();
        }
        void Start() { Build(); }
        void Update() { if (!generated && gameObject.scene.isLoaded) Build(); }
        void OnDisable()
        {
            LeaveBudget(); gameFrame.valid=sceneFrame.valid=false; Camera.onPreCull -= PrepareCamera;
            Shader.SetGlobalFloat(Valid,0);
            Shader.SetGlobalTexture(MirrorTex,Texture2D.blackTexture);
            if(mirror) { mirror.targetTexture=null; Dispose(mirror.gameObject); }
            if(gamePool) {gamePool.Release(); Dispose(gamePool);}
            if(scenePool) {scenePool.Release(); Dispose(scenePool);}
            DisposeGenerated();
        }
        void PrepareCamera(Camera cam)
        {
            if(!cam || drawingReflection || cam==mirror) return;
            bool editorView=cam.cameraType==CameraType.SceneView;
            if(!editorView && (cam.cameraType!=CameraType.Game || cam.gameObject.scene!=gameObject.scene || !cam.CompareTag("MainCamera"))) return;
            Shader.SetGlobalFloat(Valid,0);
            if(!editorView && Application.isPlaying) BudgetDetails(cam.transform.position);
            cam.depthTextureMode |= DepthTextureMode.Depth;
            if(!planarReflections || cam.orthographic || cam.pixelWidth<8 || cam.pixelHeight<8) return;
            Vector3 eye=cam.transform.position;
            float y=0;
            // Reflect the level of the current terrace. Slopes keep their own specular lighting.
            if(eye.z>24 && eye.z<60 && eye.x>24) y=3;
            else if(eye.z>60 && eye.z<124) y=(Mathf.Abs(eye.x)<12 && eye.z>84 && eye.z<102)?2.8f:.8f;
            if(eye.y<y+.12f || eye.y>y+45) return;
            if(!mirror)
            {
                var go=new GameObject("Ashlight | reflection camera",typeof(Camera));
                go.hideFlags=HideFlags.HideAndDontSave;
                mirror=go.GetComponent<Camera>(); mirror.enabled=false;
            }
            RenderTexture pool=editorView ? scenePool : gamePool;
            int w=Mathf.Clamp(Mathf.Min(editorView?Mathf.Min(576,mirrorWidth):Mathf.Min(mirrorWidth,768),cam.pixelWidth),128,1280);
            int h=Mathf.Clamp(Mathf.RoundToInt(w/cam.aspect),96,960);
            var frame=editorView?sceneFrame:gameFrame;
            if(!pool || !pool.IsCreated() || pool.width!=w || pool.height!=h)
            {
                if(pool){mirror.targetTexture=null; pool.Release(); Dispose(pool);}
                pool=new RenderTexture(w,h,24,RenderTextureFormat.DefaultHDR){
                    name="Ashlight wet stone",hideFlags=HideFlags.HideAndDontSave,
                    useMipMap=true,autoGenerateMips=false,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp
                };
                pool.Create(); frame.valid=false;
                if(editorView) scenePool=pool; else gamePool=pool;
            }
            float now=Time.realtimeSinceStartup;
            if(Application.isPlaying && frame.valid && frame.plane==y &&
                now-frame.time<(editorView ? .15f : .066f) &&
                (eye-frame.eye).sqrMagnitude<.015f && Quaternion.Angle(frame.rotation,cam.transform.rotation)<1.9f)
            {
                Shader.SetGlobalMatrix(MirrorVP,frame.vp);
                Shader.SetGlobalFloat(FloorY,y);Shader.SetGlobalTexture(MirrorTex,pool);
                Shader.SetGlobalFloat(Valid,1);
                return;
            }
            mirror.CopyFrom(cam); mirror.enabled=false; mirror.targetTexture=pool;
            mirror.cameraType=CameraType.Reflection; mirror.allowMSAA=false;
            mirror.useOcclusionCulling=false; mirror.depthTextureMode=DepthTextureMode.None;
            mirror.renderingPath=RenderingPath.Forward;
            mirror.cullingMask=cam.cullingMask & ~(1<<5);
            Matrix4x4 flip=Matrix4x4.identity; flip.m11=-1;flip.m13=2*y;
            Matrix4x4 view=cam.worldToCameraMatrix*flip;
            mirror.transform.SetPositionAndRotation(flip.MultiplyPoint(eye),Quaternion.LookRotation(flip.MultiplyVector(cam.transform.forward),flip.MultiplyVector(cam.transform.up)));
            mirror.worldToCameraMatrix=view;
            Vector3 normal=view.MultiplyVector(Vector3.up).normalized;
            Vector3 point=view.MultiplyPoint(new Vector3(0,y+.024f,0));
            Vector4 plane=new Vector4(normal.x,normal.y,normal.z,-Vector3.Dot(normal,point));
            mirror.projectionMatrix=cam.CalculateObliqueMatrix(plane);
            // Cull the hidden city and church outside the reflection's useful range.
            mirror.cullingMatrix=Matrix4x4.Perspective(cam.fieldOfView+3f,cam.aspect,.05f,64f)*view;
            bool previous=GL.invertCulling;
            try {
                drawingReflection=true;GL.invertCulling=!previous;
                Shader.SetGlobalFloat("_AshRenderingMirror",1);
                Shader.SetGlobalTexture(MirrorTex,Texture2D.blackTexture);
                mirror.Render();
                pool.GenerateMips();
            } finally {
                Shader.SetGlobalFloat("_AshRenderingMirror",0);
                GL.invertCulling=previous;drawingReflection=false;
            }
            frame.vp=mirror.projectionMatrix*view; frame.time=now; frame.eye=eye;
            frame.rotation=cam.transform.rotation;frame.valid=true;frame.plane=y;
            if(editorView)sceneFrame=frame;else gameFrame=frame;
            Shader.SetGlobalMatrix(MirrorVP,frame.vp);
            Shader.SetGlobalFloat(FloorY,y);Shader.SetGlobalTexture(MirrorTex,pool);
            Shader.SetGlobalFloat(Valid,1);
        }
        [ContextMenu("Rebuild visual dressing")]
        public void Rebuild() { DisposeGenerated(); if (isActiveAndEnabled) Build(); }
        void DisposeGenerated()
        {
            ClearBudgetDetails(); RestoreOriginals(); if (generated != null) Dispose(generated);
            generated = null;
            foreach (var m in meshes) if (m != null) Dispose(m);
            foreach (var m in materials) if (m != null) Dispose(m);
            meshes.Clear(); materials.Clear();
        }
        static void Dispose(Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }
        GameObject Part(string name, Transform parent)
        {
            var g = new GameObject(name) { hideFlags = HideFlags.DontSave };
            g.transform.SetParent(parent, false); return g;
        }
        Mesh Keep(Mesh m) { m.hideFlags=HideFlags.DontSave; meshes.Add(m); return m; }
        Material NewMat(Shader s, string n)
        {
            var m = new Material(s) { name=n, hideFlags=HideFlags.DontSave }; materials.Add(m); return m;
        }
        void RenderMesh(GameObject g, Mesh m, Material material, bool shadows)
        {
            g.AddComponent<MeshFilter>().sharedMesh=m;
            var r=g.AddComponent<MeshRenderer>(); r.sharedMaterial=material;
            r.shadowCastingMode=shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            r.receiveShadows=shadows; if(!shadows){r.lightProbeUsage=LightProbeUsage.Off; r.reflectionProbeUsage=ReflectionProbeUsage.Off; r.allowOcclusionWhenDynamic=false;}
        }
        void Build()
        {
            if (generated != null || !gameObject.scene.IsValid() || !gameObject.scene.isLoaded) return;
            generated=Part("Ashlight V7 | Cinder Abbey",transform);
            if (architecture && stone != null && trim != null && darkStone != null) { BuildArchitecture(); BuildCinderCourt(); IndexDressing(); }
            if (shafts && volumeShader != null) BuildShafts();
            if (flame && flameShader != null) BuildFlame();
        }
        void Emit(string name, MeshData data, Material mat)
        {
            if (data.vertices.Count==0) return;
            RenderMesh(Part(name,generated.transform),Keep(data.ToMesh(name)),mat,true);
        }
        void BuildArchitecture()
        {
            var masonry=new MeshData(); var caps=new MeshData(); var recess=new MeshData();
            // Northern courtyard wall: shallow lancet niches, individually jointed voussoirs, sills and cornices.
            foreach(float x in new[] {-19.9f,8f,19.9f})
                Niche(masonry,caps,recess,new Vector3(x,0,22.94f),0,3.22f,5.93f);
            foreach(float x in new[] {-14f,14f})
                Niche(masonry,caps,recess,new Vector3(x,0,22.94f),0,3.88f,6.18f);
            // Side walls: relief stays within the wall edge; corridor and central floor stay entirely open.
            foreach(float z in new[] {-15.75f,-9.25f,9.25f,15.75f})
            {
                Niche(masonry,caps,recess,new Vector3(-22.94f,0,z),-90,3.15f,5.45f);
                Niche(masonry,caps,recess,new Vector3(22.94f,0,z),90,3.15f,5.45f);
            }
            // Cornice, string course, paired gate piers and stepped capitals.
            foreach(float sign in new[] {-1f,1f})
            {
                var axis=Quaternion.identity;
                caps.Bevel(new Vector3(14.03f*sign,6.86f,22.9f),new Vector3(18f,.18f,.25f),axis,.033f);
                masonry.Bevel(new Vector3(14.03f*sign,7.22f,22.85f),new Vector3(18f,.33f,.36f),axis,.054f);
                for(int j=0;j<34;j++)
                    masonry.Bevel(new Vector3(sign*(5.32f+j*.52f),7.02f,22.72f),new Vector3(.21f,.26f,.26f),axis,.023f);
                for(int j=0;j<9;j++)
                    masonry.Bevel(new Vector3(5.58f*sign,.38f+j*.8f,22.73f),new Vector3(1.05f,.79f,.81f),axis,.049f);
                foreach(float h in new[]{.38f,1.04f,5.65f,6.04f,7.18f,7.74f})
                    caps.Bevel(new Vector3(sign*5.58f,h,22.72f),new Vector3(1.19f,.17f,1.08f),axis,.025f);
                masonry.Bevel(new Vector3(sign*5.58f,7.46f,22.6f),new Vector3(1.31f,.42f,1.07f),axis,.047f);
                for(int j=0;j<4;j++)
                    masonry.Bevel(new Vector3(sign*5.58f,7.98f+.28f*j,22.82f),new Vector3(1.45f-.305f*j,.31f,1.3f-.27f*j),axis,.053f);
                caps.Bevel(new Vector3(22.91f*sign,6.86f,0),new Vector3(.25f,.18f,46f),axis,.034f);
                masonry.Bevel(new Vector3(22.87f*sign,7.22f,0),new Vector3(.36f,.33f,46f),axis,.054f);
            }
            // Weathered parapet merlons, with gaps through which the courtyard beams enter.
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<4;i++)
                {
                    float x=side*(7.2f+i*4.25f);
                    masonry.Bevel(new Vector3(x,8.35f,23.30f),new Vector3(1.38f,.9f,.85f),Quaternion.identity,.09f);
                    caps.Bevel(new Vector3(x,8.84f,23.30f),new Vector3(1.67f,.18f,1.04f),Quaternion.identity,.045f);
                }
                for(int i=0;i<10;i++)
                {
                    float z=-20.8f+i*4.55f;
                    masonry.Bevel(new Vector3(side*23.30f,8.3f,z),new Vector3(.84f,.78f,1.30f),Quaternion.identity,.085f);
                    caps.Bevel(new Vector3(side*23.30f,8.74f,z),new Vector3(1.06f,.16f,1.57f),Quaternion.identity,.04f);
                }
            }
            // Broken stone spalls beside the walls only. They are visual, not new collision obstacles.
            var rng=new System.Random(2719);
            for(int i=0;i<72;i++)
            {
                float side=i%2==0?-1:1, z=-21.8f+(float)rng.NextDouble()*43.6f;
                float x=side*(22.11f+(float)rng.NextDouble()*.57f);
                float w=.17f+(float)rng.NextDouble()*.45f,h=.06f+(float)rng.NextDouble()*.19f,d=.15f+(float)rng.NextDouble()*.5f;
                masonry.Bevel(new Vector3(x,h*.5f,z),new Vector3(w,h,d),Quaternion.Euler(0,(float)rng.NextDouble()*180,0),Mathf.Min(.045f,h*.24f));
            }
            // Forged hoops and studs on the central stake catch the firelight.
            foreach(float h in new[]{.62f,2.13f,3.98f,4.27f,5.08f,5.82f})
            {
                for(int k=0;k<20;k++)
                {
                    float a=k*18*Mathf.Deg2Rad;
                    Vector3 radial=new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
                    var q=Quaternion.Euler(0,k*18,0);
                    caps.Bevel(radial*.507f+Vector3.up*h,new Vector3(.165f,.117f,.065f),q,.011f);
                    if(k%2==0) caps.Bevel(radial*.545f+Vector3.up*h,new Vector3(.052f,.052f,.039f),q,.014f);
                }
            }
            // Layered stone bands around the existing central pyre base.
            for(int k=0;k<12;k++)
            {
                float a=k*30*Mathf.Deg2Rad;
                Vector3 p=new Vector3(Mathf.Sin(a)*1.37f,.29f,Mathf.Cos(a)*1.37f);
                caps.Bevel(p,new Vector3(.54f,.20f,.22f),Quaternion.Euler(0,k*30,0),.035f);
            }
            Material facing=stone, edging=trim;
            if(darkStone.HasProperty("_Mineral"))
            {
                facing=new Material(darkStone){name="Honed arch surrounds",hideFlags=HideFlags.DontSave};
                facing.color=new Color(.49f,.455f,.394f);
                facing.SetFloat("_Glossiness",.49f);
                materials.Add(facing);
                edging=new Material(facing){name="Burnished bronze inlays",hideFlags=HideFlags.DontSave};
                edging.color=new Color(.53f,.36f,.19f); edging.SetFloat("_Metallic",.67f); edging.SetFloat("_Glossiness",.56f);
                materials.Add(edging);
            }
            Emit("Courtyard | masonry and weathering",masonry,facing);
            Emit("Courtyard | carved stone trim",caps,edging);
            Emit("Courtyard | shallow dark niches",recess,darkStone);
        }
        static void Niche(MeshData stone,MeshData cap,MeshData recess,Vector3 anchor,float yaw,float width,float height)
        {
            Quaternion wall=Quaternion.Euler(0,yaw,0);
            float half=width*.5f,spring=height*.60f,apex=height;
            // The dark backing and raised relief suggest recessed Gothic arches without removing wall collision.
            var outline=new List<Vector3>{ new Vector3(-half,.42f,-.025f),new Vector3(half,.42f,-.025f),new Vector3(half,spring,-.025f) };
            for(int k=1;k<=8;k++){float t=k/8f;outline.Add(new Vector3(half*(1-Mathf.Pow(t,1.22f)),Mathf.Lerp(spring,apex,t),-.025f));}
            for(int k=7;k>=0;k--){float t=k/8f;outline.Add(new Vector3(-half*(1-Mathf.Pow(t,1.22f)),Mathf.Lerp(spring,apex,t),-.025f));}
            recess.Fan(anchor,wall,outline);
            for(int j=0;j<16;j++)
            {
                float t=j*Mathf.PI/8f;
                Vector3 p=new Vector3(.48f*Mathf.Cos(t),spring+.41f+.48f*Mathf.Sin(t),-.102f);
                cap.Bevel(anchor+wall*p,new Vector3(.192f,.07f,.095f),wall*Quaternion.Euler(0,0,t*Mathf.Rad2Deg+90),.014f);
                if(j%2==0)cap.Bevel(anchor+wall*new Vector3(.24f*Mathf.Cos(t),spring+.41f+.24f*Mathf.Sin(t),-.094f),new Vector3(.47f,.034f,.07f),wall*Quaternion.Euler(0,0,t*Mathf.Rad2Deg),.008f);
            }
            foreach(float x in new[]{-.63f,.63f})
                stone.Bevel(anchor+wall*new Vector3(x,spring*.5f+.18f,-.094f),new Vector3(.105f,spring-.41f,.105f),wall,.021f);
            foreach(float sign in new[] {-1f,1f})
            {
                for(int j=0;j<5;j++)
                {
                    float h=(spring-.65f)/5f;
                    stone.Bevel(anchor+wall*new Vector3(sign*half,.65f+(j+.5f)*h,-.145f),new Vector3(.28f,h-.025f,.23f),wall,.027f);
                }
                cap.Bevel(anchor+wall*new Vector3(sign*half,.49f,-.19f),new Vector3(.49f,.31f,.34f),wall,.04f);
                cap.Bevel(anchor+wall*new Vector3(sign*half,spring,-.19f),new Vector3(.50f,.24f,.34f),wall,.035f);
                for(int k=0;k<8;k++)
                {
                    float t0=k/8f,t1=(k+1)/8f;
                    var a=new Vector3(sign*half*(1-Mathf.Pow(t0,1.22f)),Mathf.Lerp(spring,apex,t0),-.155f);
                    var b=new Vector3(sign*half*(1-Mathf.Pow(t1,1.22f)),Mathf.Lerp(spring,apex,t1),-.155f);
                    var d=b-a; float angle=Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg;
                    cap.Bevel(anchor+wall*(a+b)*.5f,new Vector3(d.magnitude+.015f,.29f,.30f),wall*Quaternion.Euler(0,0,angle),.025f);
                }
            }
            cap.Bevel(anchor+wall*new Vector3(0,.35f,-.19f),new Vector3(width+.55f,.19f,.42f),wall,.04f);
        }
        void BuildShafts()
        {
            var box=new MeshData();box.Bevel(Vector3.zero,Vector3.one,Quaternion.identity,0);Mesh proxy=Keep(box.ToMesh("Volume proxy"));
            // Parallel sunlight beams through the newly broken-up northern parapet.
            Vector3 ray=new Vector3(-.23f,-.39f,-.91f).normalized;
            float[] positions={-18f,-13.6f,-9.3f,9.3f,13.55f,17.85f};
            for(int i=0;i<positions.Length;i++)
            {
                Vector3 start=new Vector3(positions[i],8.36f,23.2f);
                Vector3 end=start+ray*23f;
                float[] widths={3.5f,5.9f,3.4f,4.1f,5.8f,2.7f};
                float[] energy={.021f,.043f,.019f,.035f,.023f,.015f};
                Beam("Courtyard sun shaft "+(i+1),proxy,start,end,widths[i],new Color(1f,.405f,.115f),energy[i]*beamStrength*1.25f,.32f,.49f);
            }
            // The open corridor receives a wider, softer backlit streak.
            Beam("North gate haze",proxy,new Vector3(0f,12f,39f),new Vector3(-3f,-1f,11.1f),9.2f,new Color(1f,.32f,.082f),.009f*beamStrength,.38f,.49f);
            // Interior, from the existing four stained-glass panels in the old church.
            foreach(float z in new[] {153f,163f,173f,183f})
            {
                Beam("Stained glass shaft "+z,proxy,new Vector3(17.39f,9.2f,z),new Vector3(-3f,-1f,z-4.9f),5.7f,new Color(1f,.29f,.062f),.036f*beamStrength,.27f,.48f);
            }
        }
        void Beam(string name,Mesh proxy,Vector3 start,Vector3 end,float diameter,Color color,float density,float near,float far)
        {
            var g=Part(name,generated.transform);Vector3 d=end-start;
            g.transform.localPosition=(start+end)*.5f;g.transform.localRotation=Quaternion.LookRotation(d,Vector3.up);g.transform.localScale=new Vector3(diameter,diameter,d.magnitude);
            var m=NewMat(volumeShader,name);m.SetColor("_BeamColor",color);m.SetFloat("_Density",density);m.SetFloat("_NearRadius",near);m.SetFloat("_FarRadius",far);m.SetFloat("_NoiseScale",.78f);
            RenderMesh(g,proxy,m,false);
        }
        void BuildFlame()
        {
            if(!flameShader.isSupported)return;
            var m=new Mesh {name="Crossed fire plane"};
            m.vertices=new[]{new Vector3(-1,0,0),new Vector3(1,0,0),new Vector3(1,3.4f,0),new Vector3(-1,3.4f,0)};
            m.uv=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up};m.triangles=new[]{0,1,2,0,2,3};m.RecalculateNormals();m.RecalculateBounds();Keep(m);
            var src=GameObject.Find("Pyre_FlameCore");
            Vector3 basePos=src!=null && src.scene==gameObject.scene
                ? transform.InverseTransformPoint(src.transform.position)-new Vector3(0,1.0f,0)
                : new Vector3(0,.6f,0);
            for(int i=0;i<9;i++)
            {
                var g=Part("Pyre | animated flame "+i,generated.transform);
                var q=Quaternion.Euler(0,i*40,0);
                g.transform.localPosition=basePos+q*new Vector3(0,-.23f,.69f);
                g.transform.localRotation=q; g.transform.localScale=new Vector3(.66f,.55f+.26f*Mathf.Sin(2.4f*i),1);
                var mat=NewMat(flameShader,"Flame "+i);mat.SetFloat("_Seed",i*8.13f);mat.SetFloat("_Power",1.58f);
                RenderMesh(g,m,mat,false);
            }
        }
        sealed class MeshData
        {
            public readonly List<Vector3> vertices=new List<Vector3>();
            readonly List<Vector3> normals=new List<Vector3>(); readonly List<Vector2> uvs=new List<Vector2>();readonly List<int> indices=new List<int>();
            void Face(Vector3 a,Vector3 b,Vector3 c)
            {
                int n=vertices.Count;Vector3 normal=Vector3.Cross(b-a,c-a).normalized;
                vertices.Add(a);vertices.Add(b);vertices.Add(c);normals.Add(normal);normals.Add(normal);normals.Add(normal);
                uvs.Add(new Vector2(a.x+a.z,a.y));uvs.Add(new Vector2(b.x+b.z,b.y));uvs.Add(new Vector2(c.x+c.z,c.y));indices.Add(n);indices.Add(n+1);indices.Add(n+2);
            }
            void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d){Face(a,b,c);Face(a,c,d);}
            public void Fan(Vector3 center,Quaternion q,List<Vector3> points)
            {
                // Input outline runs counterclockwise in the wall plane: reverse for the inward-facing normal.
                for(int i=1;i<points.Count-1;i++) Face(center+q*points[0],center+q*points[i+1],center+q*points[i]);
            }
            public void Bevel(Vector3 center,Vector3 size,Quaternion rotation,float bevel)
            {
                Vector3 h=size*.5f;float b=Mathf.Min(bevel,Mathf.Min(h.x,Mathf.Min(h.y,h.z))*.42f);
                var rows=new Vector3[4][];
                for(int k=0;k<4;k++)
                {
                    bool end=k==0||k==3;float rx=h.x-(end?b*.63f:0),rz=h.z-(end?b*.63f:0),cut=Mathf.Max(.00001f,b*.62f);
                    float y=k==0?-h.y:k==1?-h.y+b:k==2?h.y-b:h.y;
                    rows[k]=new[]{new Vector3(-rx+cut,y,-rz),new Vector3(rx-cut,y,-rz),new Vector3(rx,y,-rz+cut),new Vector3(rx,y,rz-cut),new Vector3(rx-cut,y,rz),new Vector3(-rx+cut,y,rz),new Vector3(-rx,y,rz-cut),new Vector3(-rx,y,-rz+cut)};
                    for(int i=0;i<8;i++)rows[k][i]=center+rotation*rows[k][i];
                }
                for(int k=0;k<3;k++)for(int i=0;i<8;i++){int j=(i+1)%8;Quad(rows[k][i],rows[k+1][i],rows[k+1][j],rows[k][j]);}
                Vector3 bottom=center+rotation*new Vector3(0,-h.y,0), top=center+rotation*new Vector3(0,h.y,0);
                for(int i=0;i<8;i++){int j=(i+1)%8;Face(bottom,rows[0][i],rows[0][j]);Face(top,rows[3][j],rows[3][i]);}
            }
            public Mesh ToMesh(string name)
            {
                var m=new Mesh{name=name,indexFormat=vertices.Count>65000?IndexFormat.UInt32:IndexFormat.UInt16};
                m.SetVertices(vertices);m.SetNormals(normals);m.SetUVs(0,uvs);m.SetTriangles(indices,0);m.RecalculateBounds();return m;
            }
        }
    }
}

