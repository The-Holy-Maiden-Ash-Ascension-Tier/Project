using UnityEngine;
using ShengNv.Core;
using ShengNv.Interaction;

namespace ShengNv.Rendering
{
    // Presentation only. The existing portal remains the sole owner of progression and scene loading.
    public sealed class AshGateLight : MonoBehaviour
    {
        PortalTrigger source;
        Material surface;
        Transform left, right, badge;
        float openness;
        static readonly int Open = Shader.PropertyToID("_Open");
        public void Bind(PortalTrigger trigger,Material glass,Transform l,Transform r,Transform seal)
        {
            source=trigger; surface=glass; left=l; right=r; badge=seal;
            openness=Ready()?1f:0f;
            Draw();
        }
        bool Ready() => source && GameSession.HasFlag(source.requiredFlag)
                       && GameSession.HasFlag(source.secondRequiredFlag);
        void LateUpdate()
        {
            if(!source || !surface)return;
            float next=Ready()?1:0;
            if(openness==next)return;
            openness=Mathf.MoveTowards(openness,next,Time.deltaTime*.81f);
            Draw();
        }
        void Draw()
        {
            float t=Mathf.SmoothStep(0,1,openness);
            surface.SetFloat(Open,t);
            // The leaves fold into the two stone jambs without protruding through the candle niches.
            float recess=1.745f*t;
            left.localPosition=new Vector3(-recess,0,185.11f);
            right.localPosition=new Vector3(recess,0,185.11f);
            left.localScale=right.localScale=new Vector3(1-.92f*t,1,1);
            badge.localRotation=Quaternion.Euler(0,0,t*106);
            badge.localScale=Vector3.one*Mathf.Max(.001f,1-t*1.6f);
            badge.gameObject.SetActive(t<.623f);
            right.gameObject.SetActive(t<.999f);left.gameObject.SetActive(t<.999f);
        }
    }
}