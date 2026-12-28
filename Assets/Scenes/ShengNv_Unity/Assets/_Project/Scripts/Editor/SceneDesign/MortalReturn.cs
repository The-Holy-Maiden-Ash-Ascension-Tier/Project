using UnityEngine;
using UnityEditor;
using System.Linq;
using System.Collections.Generic;
using ShengNv.Interaction;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
namespace ShengNv.EditorTools
{
 public static partial class MortalDawn
 {
    static Material Finish3(string id)=>AssetDatabase.LoadAssetAtPath<Material>(Dir+id+".mat");
    static GameObject Slab3(string label,V p,V size,string mat,bool collision=true){
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name=label;
        go.transform.SetParent(root,false);go.transform.position=p;go.transform.localScale=size;
        go.GetComponent<MeshRenderer>().sharedMaterial=Finish3(mat);
        if(!collision)Object.DestroyImmediate(go.GetComponent<BoxCollider>());
        return go;
    }
    static void Disable3(GameObject go){
        if(!go)return;
        go.SetActive(false);PrefabUtility.RecordPrefabInstancePropertyModifications(go);
    }
    // Preserve the unrelated sections of a shared street mesh.
    static void Patch3(string label,System.Func<V,bool> omit,System.Func<V,V> move=null){
        var go=GameObject.Find(label);if(!go)return;
        var mf=go.GetComponent<MeshFilter>();var m=Object.Instantiate(mf.sharedMesh);
        var v=m.vertices;var t=m.triangles;var kept=new List<int>();
        for(int j=0;j<t.Length;j+=3){
            var p=(v[t[j]]+v[t[j+1]]+v[t[j+2]])/3;
            if(omit!=null&&omit(p))continue;
            kept.Add(t[j]);kept.Add(t[j+1]);kept.Add(t[j+2]);
        }
        if(move!=null){m.vertices=v.Select(move).ToArray();}
        m.SetTriangles(kept,0);m.RecalculateNormals();m.RecalculateBounds();
        mf.sharedMesh=Save(m,"V3_"+label+".asset");
    }
    static void Narthex3(){
        var d=new Detail();
        foreach(int s in sides){
            V p=new V(10*s,0,225.695f);
            Slab3("Narthex return "+s,p+Y*6+Z*.313f,new V(4.02f,12,.614f),"HoneyStone");
            d.Cut(p+Y*.23f,new V(4,.46f,.34f),.048f,Marble(ashlar));
            d.Cut(p+Y*.5f,new V(4,.1f,.42f),.021f,Marble(limestone));
            foreach(int i in sides){
                V basePt=p+X*i*1.41f-Z*.09f;
                d.Turn(basePt,Y,Marble(limestone),12,.53f,.224f,.75f,.215f,.87f,.136f,3.8f,.126f,4,.238f,4.14f,.22f,4.16f,0);
                foreach(float h in new[]{.86f,3.82f})d.Hoop(basePt+Y*h,Y,.15f,.02f,Steel(gilt));
            }
            d.Arc(p+Y*4.12f-Z*.109f,X,Y,1.416f,.16f,Marble(limestone),0,PI,26);
            d.Arc(p+Y*4.12f-Z*.16f,X,Y,1.309f,.036f,Steel(gilt),0,PI,24);
            V c=p+Y*3.59f-Z*.085f;
            d.Hoop(c,Z,.66f,.061f,Marble(limestone),32);
            d.Hoop(c-Z*.046f,Z,.561f,.023f,Steel(gilt),32);
            for(int j=0;j<12;j++){
                V a=Wheel(j*PI/6);d.Rod(c+a*.13f,c+a*(j%2==0?.54f:.38f),.071f,.007f,Steel(gilt));
            }
            d.Turn(c,-Z,Steel(gilt),16,0,.175f,.122f,.157f,.172f,0);
            d.Cut(p+Y*1.29f-Z*.122f,new V(1.75f,.18f,.57f),.044f,Marble(limestone));
            for(int j=-3;j<=3;j++)Wax3(d,p+Y*1.38f-Z*.25f+X*j*.182f,R(.16f,.42f));
        }
        d.Commit("V3_Transept");
    }
    static void Wax3(Detail d,V p,float h){
        d.Turn(p,Y,Cloth(cream),9,0,.052f,h,.049f,h+.01f,0);
        d.Rod(p+Y*h,p+Y*(h+.139f),.038f,.003f,Finish(C(255,191,80),.65f));
    }
    static readonly Q HospRot=Q.Euler(0,-90,0);
    static V HospPos(V p)=>new V(166-p.z,p.y,188+p.x);
    static void Transfer3(Transform t){
        t.SetPositionAndRotation(HospPos(t.position),HospRot*t.rotation);
        PrefabUtility.RecordPrefabInstancePropertyModifications(t);
    }
    static void MoveHouse3(){
        // Local +Z of the entire yard now points west. The threshold lies at x=-12.
        var yard=GameObject.Find("Orphanage_Yard").transform;
        foreach(Transform t in yard)
            if(t.name.StartsWith("Gate")||t.name.StartsWith("Yard_Wall_N"))Disable3(t.gameObject);
        foreach(string name in new[]{"Orphanage_Yard","Orphanage_Building","NPC_monk","L_Orphanage","L_Lamp_15","Hospice","Grove6","Grove9","V2_Lane14"})
            Transfer3(GameObject.Find(name).transform);
        foreach(Transform t in GameObject.Find("Environment").transform)
            if(t.position.z>=179&&t.position.z<198 && (t.name.StartsWith("Prop_")||t.name=="StreetLamp_15"))Transfer3(t);
        foreach(Transform t in GameObject.Find("Mortal • Atelier").transform)
            if(t.position.z>179&&t.position.z<198&&(t.name=="Cooperage"||t.name=="Wagon"))Transfer3(t);
        foreach(string name in new[]{"V2_Lane13","V2_Lane15","V2_Joinery","V2_Precinct","Herbs6"})
            Patch3(name,null,p=>p.z>178&&p.z<198?HospPos(p):p);
        foreach(string label in new[]{"SideTower","Town_NL_20"}){
            var t=GameObject.Find("MortalSkyline/"+label).transform;
            Shift(t,t.position-X*(label=="SideTower"?19:15)+Z*(label=="SideTower"?6:12));
        }
        var cp=Object.FindObjectsOfType<CheckpointTrigger>().First(x=>x.checkpointId=="孤儿院");
        cp.transform.position=new V(-12.72f,0,188);cp.GetComponent<BoxCollider>().size=new V(1.45f,3,5.5f);
        cp.respawnPosition=new V(-14.35f,.1f,187.54f);cp.respawnYaw=270;
        // Seal the old north gate. A straight road remains free all the way to the cathedral.
        Slab3("Yard back fence",new V(-32.24f,1.3f,188),new V(.54f,2.6f,20.56f),"BlueLias");
        Slab3("Processional road",new V(0,-.105f,188),new V(14,.21f,20),"Rainwashed");
        Slab3("Lane foundation",new V(-9.5f,-.105f,188),new V(5,.21f,20),"Rainwashed");
        var d=new Detail();
        void Wall(V a,V b,float height){
            V c=(a+b)*.5f;V size=b-a;
            bool along=Abs(size.z)>Abs(size.x);
            V span=new V(Abs(size.x),0,Abs(size.z))+(along?X:Z)*.48f;
            Slab3("Lane wall",c+Y*height*.5f,span+Y*height,"BlueLias");
            d.Cut(c+Y*(height+.05f),span+new V(.18f,.16f,.18f),.038f,Marble(limestone));
            d.Cut(c+Y*.131f,span+new V(.114f,.26f,.114f),.029f,Marble(ashlar));
        }
        Wall(new V(7.21f,0,178),new V(7.21f,0,198.43f),2.82f);
        Wall(new V(-12,0,177.8f),new V(-4,0,177.8f),2.62f);
        Wall(new V(4,0,177.8f),new V(7.43f,0,177.8f),2.62f);
        Wall(new V(-12,0,198.19f),new V(-7,0,198.19f),2.63f);
        foreach(int s in sides){
            V a=new V(-11.93f,0,188+2.42f*s),b=new V(-6.48f,0,a.z);
            Wall(a,b,1.02f);
            Wall(b,new V(b.x,0,188+s*10),1.02f);
            Wall(new V(-11.68f,0,188+s*2.35f),new V(-11.68f,0,188+s*4.2f),2.59f);
            foreach(V q in new[]{a,b,new V(7.08f,0,a.z),new V(7.08f,0,188+8.13f*s)}){
                float h=q==a?3.55f:q==b?1.31f:3.02f;
                d.Cut(q+Y*h*.5f,new V(.68f,h,.68f),.046f,Marble(ashlar));
                d.Cut(q+Y*.22f,new V(.87f,.44f,.87f),.05f,Marble(limestone));
                d.Cut(q+Y*h,new V(.9f,.23f,.9f),.048f,Marble(limestone));
                d.Turn(q+Y*h,Y,Marble(ashlar),8,.12f,.29f,.22f,.33f,.51f,.125f,.68f,.003f);
                Solid("Garden pier",q+Y*h*.5f,new V(.69f,h,.69f));
            }
            Lantern(d,b+X*.85f+Z*s*.39f,Z*-s);
            Lantern(d,new V(5.78f,0,188+s*5.57f),-X);
            for(int j=0;j<45;j++){
                V p=new V(R(-11.07f,-7.51f),0,188+s*R(3.43f,9.27f));
                d.Plant(p,11,R(.86f,1.56f));if(j%3==0)d.Rock(p,new V(.4f,.35f,.63f),ashlar);
            }
            Fir(d,new V(-9,0,188+s*6.86f),s<0?6.6f:7.7f);
            for(int j=0;j<27;j++){
                V p=new V(6.43f,0,188+s*R(.12f,9.89f));d.Plant(p,11,R(.66f,1.48f));
                if(j%4==0)d.Vine(p+X*.5f+Y*2.96f,Z,-X,R(.82f,2.7f));
            }
        }
        // Travertine setts with a gently bending centreline lead right up to the doorstep.
        for(int j=0;j<47;j++){
            float u=(j+.5f)/47;
            float x=-3.48f-20.2f*u,z=188-1.5f*SmoothStep(0,1,Clamp01((u-.39f)/.58f));
            float w=1.34f+.63f*Pow(1-u,7)+.21f*Sin(u*PI);
            for(int k=-3;k<=3;k++){
                float len=w*2/7;
                d.Cut(new V(x,.009f,z+k*len),new V(.421f,.040f,len-.01f),.012f,Marble(Var(k==0||Abs(k)==3?limestone:ashlar,.165f)));
            }
            foreach(int s in sides)d.Cut(new V(x,.021f,z+s*(w+.095f)),new V(.42f,.069f,.176f),.015f,Marble(slate));
        }
        V arch=new V(-11.93f,3.46f,188);
        d.Arc(arch,Z,Y,2.42f,.28f,Marble(limestone),0,PI,34);
        d.Arc(arch+X*.116f,Z,Y,2.16f,.078f,Steel(gilt),0,PI,32);
        foreach(int s in sides){
            V b=arch+Z*s*1.16f;d.Rod(b+Y*.69f,b+Y*2.07f,.03f,.03f,Steel(iron));
        }
        d.Cut(arch+Y*.635f,new V(.21f,.9f,3.1f),.077f,Wood(dark));
        foreach(int s in sides)d.Cut(arch+Y*(.635f+s*.381f)+X*.11f,new V(.07f,.045f,3.01f),.014f,Steel(gilt));
        Sign3(arch+Y*.636f+X*.116f);
        for(int i=0;i<32;i++){
            float z=178.37f+i*.617f;
            foreach(int s in sides){
                if(s==-1&&Abs(z-188)<2.13f)continue;
                d.Cut(new V(s*3.44f,.021f,z),new V(.35f,.088f,.604f),.015f,Marble(Var(limestone,.09f)));
            }
        }
        d.Commit("V3_PilgrimsLane");
    }
    static void Sign3(V p){
        // Draw gilded strokes in the plane of the wood, with no external font dependency.
        var d=new Detail();
        void Line(int letter,params int[] pts){
            V Pt(int key)=>p+X*.017f+Z*((letter-1)*.86f+(key/100-10)*.033f)+Y*((10-key%100)*.033f);
            for(int j=1;j<pts.Length;j++)d.Rod(Pt(pts[j-1]),Pt(pts[j]),.022f,.016f,cream,6);
        }
        Line(0,103,803,506,609,616,519,319);Line(0,111,909);
        Line(0,1802,1004,1009,915,718);Line(0,1304,1317,1616);Line(0,1603,1712,1918);Line(0,1414,1618);
        Line(1,602,610,514,317,118);Line(1,1202,1216,1318,1818,1914);
        Line(2,118,102,602,409,612,614,415,315);Line(2,1101,1304);Line(2,706,704,1904,1806);
        Line(2,807,1707);Line(2,610,1910);Line(2,1110,1015,818,619);Line(2,1410,1417,1518,1818,1915);
        d.Bake("V3_HospiceSign",light);
    }
    static void Torn3(Detail d,V p,float w,float h){
        d.Rod(p-X*w*.64f,p+X*w*.64f,.08f,.08f,bronze);
        var tears=Enumerable.Range(0,31).Select(i=>R(0,.41f)+(i%7==0?.93f:0)).ToArray();
        V At(int i,int j){
            float u=i/30f-.5f,t=j/22f;
            return p+X*u*w-Y*(h*t-Pow(t,5)*(tears[i]+Abs(u)*1.1f))-Z*(.136f+.15f*Sin(u*31+t*3)+.196f*Sin(7*u)*t);
        }
        for(int i=0;i<30;i++)for(int j=0;j<22;j++){
            if(j>15&&R(0,1)<.06f)continue;
            Color c=(i==2||i==27||i==14&&j>3&&j<14||j==7&&i>8&&i<20)?bronze:wine;
            d.Face(At(i,j),At(i+1,j),At(i+1,j+1),c*Lerp(1,.34f,Pow(j/22f,3)),At(i,j+1));
        }
    }
    static void Rebuild3(){
        // Re-use the exact nave, chambers and tower from 01_Hell. No enemies, triggers or Hell lighting.
        foreach(string label in new[]{"OldChurch_Ruins","Link_RuinToResidential","Abbey","AbbeyGlass","Remnants","V2_Lane0","V2_Lane1","Grove0","Grove8","Grove12","Herbs0","V2_AshGrove0","V2_Coping","V2_CloisterGrove","StreetLamp_16","L_Lamp_16"})
            Disable3(GameObject.Find(label));
        foreach(Transform t in GameObject.Find("Environment").transform)
            if(t.name.StartsWith("Prop_")&&t.position.z<30)Disable3(t.gameObject);
        foreach(Transform t in GameObject.Find("Mortal • Atelier").transform)
            if(t.name.StartsWith("Abbey /"))Disable3(t.gameObject);
        Patch3("V2_AbbeyBoundary",p=>p.z<35);
        Patch3("V2_Joinery",p=>p.z<35);
        Patch3("StreetLight",p=>p.z<35);
        // z=168 in the first scene is z=8 here. Turn the structure towards the street.
        foreach(string key in new[]{"OldChurch/OldChurch_Complete","Hell/OldChurch_GothicCrown"}){
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Modules/"+key+".prefab");
            var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefab,root);
            obj.transform.SetPositionAndRotation(Z*36,Q.Euler(0,180,0));
            PrefabUtility.RecordPrefabInstancePropertyModifications(obj.transform);
            foreach(var r in obj.GetComponentsInChildren<MeshRenderer>()){
                string n=r.name;
                if(n.StartsWith("StainedGlass_E")||n=="StainedGlass_BrokenWing"||n.Contains("Flame")||r.transform.parent.name=="Prop_Brazier"){Change(r,null);continue;}
                string id=n.StartsWith("Floor")?"V3_AshFloor":n.Contains("Roof")||n.Contains("Spire")||n.Contains("Louver")?"BlueLias":
                    n.Contains("SealedDoor")||n.Contains("Desk")||n.Contains("Chair")||n.StartsWith("Keeper_")?"Oak":
                    n.Contains("Wall")||n.Contains("Nave")||n.Contains("Narthex")||n.Contains("Tower_Body")?"V3_AshStone":"CarvedLime";
                Change(r,Finish3(id));
            }
        }
        // Replace the former 10 m passage by a 4 m apron outside the intact vestibule.
        Slab3("Old gate pavement",new V(0,-.106f,38),new V(8,.21f,4),"Rainwashed");
        var d=new Detail();var glass=new Detail();var stone=new Detail();var shafts=new Detail();
        foreach(int s in sides){
            Slab3("Street return",new V(4.3f*s,2.52f,38.21f),new V(.6f,5.04f,3.8f),"BlueLias");
            Slab3("Upper side lintel",new V(18,9.5f,s<0?10:21),new V(.6f,13,2.01f),"V3_AshStone");
            d.Cut(new V(4.3f*s,5.13f,38.21f),new V(.81f,.23f,4),.036f,Marble(ashlar));
            for(int i=0;i<8;i++)d.Vine(new V(3.88f*s,5.21f,R(36.8f,39.7f)),Z,-X*s,R(.45f,2.5f));
            var post=new V(2.26f*s,0,35.81f);
            d.Turn(post,Y,Marble(limestone),12,0,.49f,.31f,.49f,.43f,.31f,.56f,.27f,4.52f,.28f,4.74f,.42f,5,.44f);
            Lantern(d,post+X*s*1.14f-Z*.34f,-X*s);
            foreach(float x in new[]{6.31f,12.58f}){
                V q=new V(x*s,0,29.52f);
                d.Turn(q,Y,Marble(ashlar),14,0,.85f,.48f,.87f,.62f,.72f,.87f,.59f,5.51f,.54f,5.94f,.74f,6.17f,.81f,6.31f,.68f,13.7f,.63f,14,.77f,14.4f,1,16,1);
                Solid("Nave jamb",q+Y*6,new V(1.11f,12,1.08f));
            }
            Torn3(stone,new V(s*9.39f,11.86f,29.4f),2.15f,6.9f);
            Torn3(stone,new V(s*12.23f,13.34f,-9.41f),2.63f,8.36f);
            for(int j=0;j<4;j++){
                V a=new V(s*16.2f,0,-6+10*j);
                d.Cut(a+Y*.213f,new V(2.09f,.43f,2.09f),.062f,Marble(slate));
                d.Turn(a,Y,Marble(ashlar),16,.39f,1,.6f,1.03f,.77f,.81f,.94f,.77f,10.6f,.749f,10.82f,.91f,11.03f,1,11.33f,1.14f,11.4f,.78f,15.95f,.71f);
                for(int k=0;k<8;k++){
                    V off=Rad(k*PI/4)*.707f;
                    d.Rod(a+off+Y*.76f,a+off+Y*10.67f,.139f,.126f,Marble(Var(limestone)),8);
                }
                foreach(float h in new[]{.89f,3.21f,10.62f,10.91f,11.19f})d.Hoop(a+Y*h,Y,h>10.9f?1.06f:.872f,.052f,Marble(limestone));
                if(j<3){
                    V c=a+Z*5+Y*10.9f;
                    d.Arc(c,Z,Y,4.77f,.33f,Marble(limestone),0,PI,32);
                    d.Arc(c-X*s*.13f,Z,Y,4.37f,.102f,Marble(slate),0,PI,32);
                    V window=new V(17.59f*s,5.3f,c.z);
                    for(int k=-1;k<=1;k++){
                        V bottom=window+Z*k*.98f;float h=k==0?6.55f:5.74f;
                        d.Cut(bottom+Y*h*.5f,new V(.091f,h,1.12f),.04f,Marble(dark));
                        V mid=bottom-X*s*.063f;
                        for(int f=0;f<11;f++){
                            V low=mid+Y*f*h/11;
                            Color hue=(f+k+j)%4==0?C(145,182,193):f%3==0?C(218,142,58):C(251,218,156);
                            if(R(0,1)<.083f)hue=C(48,65,68);
                            glass.Face(low-Z*.423f,low+Z*.423f,low+Z*.423f+Y*(h/11-.036f),hue,low-Z*.423f+Y*(h/11-.036f));
                            V m=low-X*s*.015f+Y*.03f;
                            foreach(int b in sides)d.Rod(m+Z*.42f*b,m-Z*.42f*b+Y*(h/11-.026f),.012f,.012f,Steel(iron),4);
                        }
                        d.Arc(mid+Y*(h-.32f),Z,Y,.467f,.09f,Marble(ashlar));
                    }
                    d.Cut(window-Y*.05f,new V(.51f,.23f,3.56f),.034f,Marble(limestone));
                    if(s>0)for(int f=0;f<4;f++){
                        V begin=window+Y*4.74f-X*.26f+Z*(f-1.5f)*.8f;
                        V end=begin-X*16.8f-Y*10.89f-Z*6.16f;
                        float width=f==0?1.19f:.47f;
                        Color tone=C(255,215,146);tone.a=f==0?.17f:.24f;
                        shafts.Face(begin-Z*width,begin+Z*width,end+Z*width*1.6f,tone,end-Z*width*1.6f);
                        shafts.Face(begin-Y*width,begin+Y*width,end+Y*width*1.55f,tone,end-Y*width*1.55f);
                    }
                }
                if(s<0||j%2==0)for(int k=0;k<9;k++)d.Vine(a-X*s*.88f+Z*R(-.68f,.68f)+Y*11.35f,Z,-X*s,R(1,5.13f));
                for(int k=0;k<18;k++){
                    V q=a-X*s*R(.25f,3.76f)+Z*R(-1.83f,1.82f);float w=R(.076f,.64f);
                    d.Rock(q,new V(w,w*R(.45f,1.15f),w*.88f),Var(ashlar,.37f));
                    if(k%3==0)d.Plant(q,9,R(.56f,1.12f));
                }
            }
        }
        // The nave is still clear for the guardian's arena. Ribs spring from the original bays.
        foreach(float z in new[]{-6,4,14,24}){
            foreach(float edge in new[]{-.31f,.31f}){
                V Rib(float a)=>new V(16.2f*Cos(a),11.16f+4.77f*Sin(a),z+edge);
                for(int k=0;k<38;k++)d.Rod(Rib(PI*k/38),Rib(PI*(k+1)/38),.243f,.243f,Marble(Var(ashlar)),8);
            }
            d.Turn(Z*z+Y*15.37f,Y,Steel(gilt),12,0,.07f,.25f,.54f,.64f,.71f);
        }
        // The vestibule carries the rosette of the old church, with its broken-wing motif facing the stairs.
        stone.Arch(new V(0,6.07f,29.2f),6.02f,3.07f,.61f,limestone,34);
        stone.Arch(new V(0,6.07f,29.08f),5.87f,2.9f,.19f,slate,34);
        stone.Arch(new V(0,5,35.62f),2.06f,2.15f,.36f,limestone,23);
        Rose(stone,glass,new V(0,12.73f,29.26f),2.79f);
        // The original sealed staircase was open to the sky. Enclose it on the mortal side.
        Slab3("Stair vault",new V(0,8.14f,-13.21f),new V(7.23f,.32f,6.76f),"V3_AshStone");
        Slab3("Trial chamber sill",new V(17.76f,.096f,21),new V(.51f,.192f,1.98f),"CarvedLime");
        foreach(float z in new[]{10,21}){
            V head=new V(17.53f,3.01f,z);
            d.Arc(head,Z,Y,1.15f,.155f,Marble(limestone),0,PI,22);
            d.Arc(head-X*.11f,Z,Y,1.01f,.041f,Steel(gilt),0,PI,24);
            foreach(int s in sides){
                V a=head-Y*3.01f+Z*s*1.14f;
                d.Turn(a,Y,Marble(ashlar),10,0,.219f,.22f,.211f,.34f,.134f,2.77f,.131f,2.94f,.205f,3.07f,.19f,3.08f,0);
                for(int j=0;j<3;j++)d.Vine(a+Y*3.23f-X*.203f+Z*R(-.12f,.12f),Z,-X,R(.37f,1.27f));
            }
            d.Hoop(head+Y*.53f-X*.12f,X,.26f,.038f,Steel(gilt),24);
        }
        foreach(int s in sides){
            foreach(float z in new[]{-1f,19}){
                V foot=new V(s*15.5f,0,z);
                d.Turn(foot,Y,Marble(slate),10,0,.531f,.18f,.54f,.23f,.432f,.41f,.384f,.88f,.328f,1.07f,.452f,1.19f,.44f);
                d.Turn(foot,Y,Steel(iron),16,1.04f,.356f,1.19f,.663f,1.42f,.754f,1.44f,.701f,1.23f,.605f,1.2f,.0f);
                foreach(float h in new[]{1.31f,1.41f})d.Hoop(foot+Y*h,Y,.742f,.031f,Steel(gilt));
                for(int j=0;j<25;j++)d.Rock(foot+Y*1.232f+Rad(R(0,2*PI))*R(.05f,.52f),new V(.12f,.15f,.12f),C(50,41,37));
            }
            foreach(float z in new[]{-5.8f,14.4f,24.3f}){
                V a=new V(13.45f*s,.1f,z);
                for(int j=0;j<5;j++){
                    V v=a+new V(R(-1.3f,1.3f),.136f+j*.106f,R(-.9f,.9f));
                    d.Cut(v,new V(.25f,.19f,R(1.37f,4.07f)),.032f,Wood(C(62,46,34)),Q.Euler(R(-9,9),R(-51,51),R(-8,8)));
                    d.Rock(v-Y*.17f,new V(.54f,.5f,.64f),slate);
                }
                V basePt=a-X*s*1.53f;
                d.Rod(basePt,basePt+X*s*3.71f+Y*3.41f,.16f,.127f,Wood(dark),7);
            }
            V t=new V(3.43f*s,0,-9.66f);
            d.Turn(t,Y,Marble(limestone),12,0,.56f,.44f,.54f,.56f,.35f,7.36f,.333f,7.55f,.52f,7.96f,.53f,8.08f,0);
            d.Cut(new V(2.35f*s,2.49f,36.73f),new V(.58f,5,.5f),.061f,Marble(ashlar));
            foreach(float y in new[]{.33f,4.88f})d.Cut(new V(2.35f*s,y,36.73f),new V(.91f,.52f,.77f),.045f,Marble(limestone));
            for(int j=0;j<7;j++)d.Vine(new V(s*R(2.15f,3.59f),R(6.6f,7.3f),36.76f),X,Z,R(1.37f,4.3f));
        }
        d.Arc(new V(0,5.04f,36.73f),X,Y,2.36f,.27f,Marble(ashlar),0,PI,28);
        d.Arc(new V(0,5.04f,36.81f),X,Y,2.04f,.072f,Steel(gilt),0,PI,32);
        d.Arc(new V(0,8.04f,-9.66f),X,Y,3.43f,.28f,Marble(ashlar),0,PI,38);
        // Keep the central void and one missing wing readable from the nave.
        V disc=new V(0,12.24f,-9.39f);
        d.Turn(disc,Z,Steel(iron),48,0,2.55f,.065f,2.57f,.071f,0);
        d.Hoop(disc+Z*.141f,Z,2.56f,.143f,Marble(limestone),48);
        d.Hoop(disc+Z*.166f,Z,2.25f,.057f,Steel(gilt),48);
        for(int i=0;i<32;i++){
            V c=disc+Z*.12f;
            V a=Wheel(PI*i/16+.014f),b=Wheel(PI*(i+1)/16-.014f);
            Color tint=i%2==0?C(86,125,151):C(157,183,170);
            glass.Face(c+a*.93f,c+b*.93f,c+b*2.186f,tint,c+a*2.186f);
            d.Rod(c+a*.881f,c+a*2.26f,.033f,.048f,Steel(gilt));
        }
        d.Hoop(disc+Z*.179f,Z,.88f,.071f,Steel(gilt),32);
        foreach(int s in sides)for(int j=0;j<(s>0?6:2);j++){
            V p=disc+Z*.241f+X*.193f*s-Y*.134f*j;
            V tip=disc+Z*.24f+X*s*(1.75f-.064f*j)+Y*(1.147f-j*.398f);
            glass.Face(p,tip,p+Y*.175f,C(255,195,85),tip*.24f+p*.76f+Y*.11f);
        }
        // Thin, branching fissures in the intact masonry.
        foreach(int s in sides)for(int k=0;k<8;k++){
            V q=new V(s*R(7.5f,16),R(4.6f,14.58f),k%2==0?29.686f:-9.985f);
            for(int j=0;j<13;j++){
                V next=q+new V(R(-.45f,.37f),R(-.38f,-.08f),0);
                d.Face(q-X*.031f,q+X*.031f,next+X*.024f,Marble(dark),next-X*.024f);
                if(j%3==0)d.Face(q-X*.024f,q+X*.024f,q+X*R(-.57f,.53f)-Y*.33f,Marble(dark));
                q=next;
            }
        }

        for(int i=0;i<4;i++){
            int s=i%2==0?1:-1;float z=i<2?28.87f:-9.24f;
            V a=new V(s*(i<2?6.22f:3.64f),0,z);
            for(int k=0;k<18;k++){
                V q=a+Rad(R(0,PI*2))*R(.71f,3);q.z=i<2?Min(29.33f,q.z):Max(-9.65f,q.z);
                float r=R(.089f,.56f);d.Rock(q,new V(r,.91f*r,1.2f*r),Var(slate,.36f));
            }
            Lantern(d,a-X*s*1.248f+Z*(i<2?-.15f:1.55f),-X*s);
        }
        for(int i=0;i<17;i++)Wax3(d,new V(7+R(-1.47f,1.47f),1.105f,-7+R(-.51f,.51f)),R(.14f,.63f));
        // Scorched stone inlay and radial fractures at the exact boss position.
        V centre=new V(0,.014f,8);
        foreach(float r in new[]{4.64f,4.79f,5.47f})
            d.Hoop(centre,Y,r,.019f,Steel(r<4.7f?iron:gilt),104);
        for(int k=0;k<48;k++){
            V a=Rad(PI*k/24),b=Rad(PI*(k+1)/24);
            d.Face(centre+a*4.84f,centre+Rad(PI*(k+.5f)/24)*5.39f,centre+b*4.84f,Steel(k%4==0?gilt:iron));
            if(k%3!=0)continue;
            V c=centre+a*R(.62f,4.28f);
            for(int j=0;j<13;j++){
                V next=c+a*R(.12f,.58f)+Rad(R(0,PI*2))*.275f;
                V wide=V.Cross(next-c,Y).normalized*(.048f-.0034f*j);
                d.Face(c+wide,c-wide,next-wide*.74f,Marble(C(33,31,27)),next+wide*.74f);c=next;
            }
        }
        d.Commit("V3_Memory");stone.Bake("V3_Vault");glass.Bake("V3_Rose",light);shafts.Bake("V3_Shafts",rays);
    }
    public static void ReturnToAbbey(){
        if(GameObject.Find("Mortal • Return"))return;
        root=new GameObject("Mortal • Return").transform;
        random=new System.Random(18431);craft=Finish3("V2_Atelier");
        relief=Finish3("Carving");rays=Finish3("Daylight");light=Finish3("Aureole");
        foreach(string id in new[]{"AshStone","AshFloor"}){
            var m=new Material(Finish3(id=="AshStone"?"BlueLias":"Sanctuary"));
            m.SetFloat("_Abbey",1);m.SetTexture("_Contact",Texture2D.whiteTexture);
            Save(m,"V3_"+id+".mat");
        }
        Rebuild3();MoveHouse3();Narthex3();AssetDatabase.SaveAssets();
    }
 }
}