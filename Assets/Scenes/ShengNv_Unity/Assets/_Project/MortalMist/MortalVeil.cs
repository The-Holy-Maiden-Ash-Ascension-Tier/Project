using UnityEngine;
namespace ShengNv.Rendering
{
    [ExecuteAlways, RequireComponent(typeof(Camera)), DisallowMultipleComponent]
    public sealed class MortalVeil : MonoBehaviour
    {
        public Material atmosphere;
        public Material sky;
        [Range(0,2)] public float density = 1;
        Camera lens;
        Material instance;
        void OnEnable(){
            lens=GetComponent<Camera>();
            lens.depthTextureMode |= DepthTextureMode.Depth;
        }
        void Start(){
            if(Application.isPlaying) ApplySky();
        }
        public void ApplySky(){
            RenderSettings.fog=true;
            RenderSettings.fogMode=FogMode.Exponential;
            RenderSettings.fogColor=new Color(.626f,.677f,.69f);
            RenderSettings.fogDensity=.0058f;
            if(sky) RenderSettings.skybox=sky;
        }
        void OnDisable(){
            if(instance) {
                if(Application.isPlaying)Destroy(instance);
                else DestroyImmediate(instance);
            }
            instance=null;
        }
        void OnRenderImage(RenderTexture source,RenderTexture destination){
            if(!atmosphere||!atmosphere.shader.isSupported||!lens||lens.orthographic||density<=0){
                Graphics.Blit(source,destination);return;
            }
            if(!instance||instance.shader!=atmosphere.shader){
                if(instance)DestroyImmediate(instance);
                instance=new Material(atmosphere){hideFlags=HideFlags.HideAndDontSave};
            }
            float half=Mathf.Tan(lens.fieldOfView*Mathf.Deg2Rad*.5f);
            instance.SetVector("_Across",transform.right*(half*lens.aspect));
            instance.SetVector("_Upward",transform.up*half);
            instance.SetVector("_Ahead",transform.forward);
            instance.SetVector("_Eye",transform.position);
            instance.SetFloat("_Density",density);
            Graphics.Blit(source,destination,instance,0);
        }
    }
}
