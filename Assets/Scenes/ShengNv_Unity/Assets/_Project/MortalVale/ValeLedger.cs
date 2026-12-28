using UnityEngine;
using ShengNv.Core;
namespace ShengNv {
    public sealed class ValeLedger : MonoBehaviour {
        public Transform traveler;
        public string title;
        [TextArea] public string[] pages;
        int page;
        void Update(){
            if(!traveler||pages.Length==0||Vector3.Distance(traveler.position,transform.position)>2.25f)return;
            Hud.SetPrompt("[E] 阅读《"+title+"》  "+(page+1)+"/"+pages.Length);
            if(!Input.GetKeyDown(KeyCode.E))return;
            Hud.ShowBanner(pages[page],6f);
            page=(page+1)%pages.Length;
        }
    }
}
