using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class RehabTimerView : MonoBehaviour {
    private RectTransform card, fill;
    private TMP_Text number, caption;
    private Camera viewer;
    private float total;
    private bool visible;
    private static readonly Color Teal=new Color(.33f,.87f,.8f);
    public void Initialize(TMP_Text source) {
        if(card!=null)return;
        viewer=Camera.main;
        var go=new GameObject("Session timer",typeof(RectTransform),typeof(Canvas));
        card=(RectTransform)go.transform;card.SetParent(transform,false);card.sizeDelta=new Vector2(280,130);
        var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.WorldSpace;canvas.worldCamera=viewer;
        var background=go.AddComponent<Image>();background.sprite=RehabMenuSkin.Rounded();background.type=Image.Type.Sliced;
        background.color=new Color(.063f,.114f,.176f,.97f);background.raycastTarget=false;
        caption=Label("TIME REMAINING",20,16,240,24,18,source);
        caption.color=Teal;
        number=Label("0:00",20,43,240,57,44,source);number.fontStyle=FontStyles.Bold;
        var track=Box(card,"Countdown track",20,111,240,5,new Color(.15f,.23f,.33f));
        fill=Box(track,"Remaining",0,0,240,5,Teal);
        card.gameObject.SetActive(false);
    }
    private TMP_Text Label(string value,float x,float y,float w,float h,float size,TMP_Text source) {
        var rt=Rect(card,value,x,y,w,h);var text=rt.gameObject.AddComponent<TextMeshProUGUI>();
        text.font=source!=null?source.font:TMP_Settings.defaultFontAsset;text.text=value;text.fontSize=size;
        text.color=Color.white;text.raycastTarget=false;text.enableWordWrapping=false;return text;
    }
    private static RectTransform Rect(Transform parent,string name,float x,float y,float w,float h) {
        var go=new GameObject(name,typeof(RectTransform));var rt=(RectTransform)go.transform;rt.SetParent(parent,false);
        rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(0,1);rt.anchoredPosition=new Vector2(x,-y);rt.sizeDelta=new Vector2(w,h);return rt;
    }
    private static RectTransform Box(Transform parent,string name,float x,float y,float w,float h,Color color) {
        var rt=Rect(parent,name,x,y,w,h);var image=rt.gameObject.AddComponent<Image>();image.color=color;image.raycastTarget=false;return rt;
    }
    public void Show() {
        if(card==null)return;
        if(!visible) {
            if(viewer==null)viewer=Camera.main;
            if(viewer!=null) {
                // Establish a stable world location at the start of the timed exercise, away from the hands.
                card.position=viewer.transform.TransformPoint(new Vector3(.32f,.2f,1.1f));
                card.rotation=viewer.transform.rotation;
            }
            var scale=transform.lossyScale;
            card.localScale=new Vector3(.001f/Mathf.Max(.00001f,Mathf.Abs(scale.x)),.001f/Mathf.Max(.00001f,Mathf.Abs(scale.y)),.001f/Mathf.Max(.00001f,Mathf.Abs(scale.z)));
        }
        visible=true;card.gameObject.SetActive(true);
    }
    public void Hide() {visible=false;total=0;if(card!=null)card.gameObject.SetActive(false);}
    public void SetTime(float seconds) {
        Show();if(number==null)return;
        seconds=Mathf.Max(0,seconds);total=Mathf.Max(total,seconds);
        int remaining=Mathf.CeilToInt(seconds);number.text=(remaining/60)+":"+(remaining%60).ToString("00");
        Color color=seconds<=0?new Color(1,.39f,.34f):seconds<=5?new Color(1,.75f,.32f):Teal;
        number.color=seconds<=5?color:Color.white;caption.text=seconds<=0?"TIME COMPLETE":"TIME REMAINING";
        caption.color=color;fill.GetComponent<Image>().color=color;fill.sizeDelta=new Vector2(total>0?240*seconds/total:0,5);
    }
}
