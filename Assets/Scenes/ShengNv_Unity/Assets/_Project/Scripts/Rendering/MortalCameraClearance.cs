using UnityEngine;
namespace ShengNv.Rendering
{
    // Resolve the existing follow camera after its controller sets the desired pose.
    // The trigger volumes and the player's own controller never obstruct the lens.
    [DefaultExecutionOrder(500)]
    [RequireComponent(typeof(Camera))]
    public sealed class MortalCameraClearance : MonoBehaviour
    {
        public Transform subject;
        readonly RaycastHit[] obstacles = new RaycastHit[24];
        float boom;
        Camera lens;
        void Awake(){lens=GetComponent<Camera>();}
        void LateUpdate()
        {
            if(!subject || !lens.enabled)return;
            Vector3 eye=subject.position+Vector3.up*1.5f;
            Vector3 offset=transform.position-eye;
            float requested=offset.magnitude;
            if(requested<.01f)return;
            Vector3 dir=offset/requested;
            float radius=lens.nearClipPlane*Mathf.Tan(lens.fieldOfView*Mathf.Deg2Rad*.5f)*Mathf.Sqrt(1+lens.aspect*lens.aspect)+.045f;
            float clear=requested;
            int n=Physics.SphereCastNonAlloc(eye,radius,dir,obstacles,requested,~0,QueryTriggerInteraction.Ignore);
            for(int j=0;j<n;j++){
                var hit=obstacles[j];
                if(hit.transform==subject||hit.transform.IsChildOf(subject))continue;
                clear=Mathf.Min(clear,Mathf.Max(.20f,hit.distance-.055f));
            }
            boom=boom<=0?clear:Mathf.Min(clear,Mathf.MoveTowards(boom,clear,12*Time.unscaledDeltaTime));
            transform.position=eye+dir*boom;
        }
    }
}
