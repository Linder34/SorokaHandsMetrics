using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Presentation only: keeps the original Canvas, Meta interaction surfaces and settings callbacks.</summary>
public sealed class RehabMenuSkin : MonoBehaviour {
    public sealed class Settings {
        public int stage;
        public Toggle[] hands, distances, sizes, rings, heights;
        public Toggle endless, timed, hold;
        public Slider trials, seconds, holdSeconds;
        public Action start, reset;
    }
    private static readonly Color Background = Hex("101D2D"), Surface = Hex("1A2B40"), Control = Hex("253B53");
    private static readonly Color Ink = Hex("F2F7FC"), Muted = Hex("AFBED0"), Accent = Hex("55DECB"), Selected = Hex("247E79");
    private static readonly string[] Titles = { "Balloon pop", "Light orbs", "Pick & place", "Follow the path" };
    private static readonly string[] Descriptions = {
        "Reach toward a balloon and touch it to pop.", "Grasp a glowing orb and hold to charge it.",
        "Pick up an object and release it in the target area.", "Guide an object through the rings, then place it." };
    private readonly List<Action> refresh = new List<Action>();
    private TMP_FontAsset font;
    private static Sprite rounded;
    private RectTransform panel;
    private TMP_Text scoreValue, scoreCaption, scoreHeading;
    private RectTransform scoreFill;
    public const float WorldSizeMultiplier = 2f;
    private sealed class Navigation {
        public Component source;
        public UnityEventBase events;
        public UnityAction invoke;
    }
    private static Navigation[] NavigationControls(GameObject root) {
        var controls = new List<Navigation>();
        foreach (var button in root.GetComponentsInChildren<Button>(true))
            controls.Add(new Navigation { source=button, events=button.onClick, invoke=button.onClick.Invoke });
        foreach (var toggle in root.GetComponentsInChildren<Toggle>(true)) {
            var source=toggle;
            controls.Add(new Navigation { source=source, events=source.onValueChanged, invoke=()=>source.onValueChanged.Invoke(true) });
        }
        return controls.ToArray();
    }

    public static void Install(GameObject main, GameObject[] stages, UnityAction back) {
        if (main != null) BuildMain(main);
        for (int i = 0; i < stages.Length; i++) {
            var root = stages[i];
            if (root == null) continue;
            Settings settings = null;
            switch (i) {
                case 0: settings = root.GetComponentInChildren<Stage1SettingsUI>(true)?.PresentationSettings(); break;
                case 1: settings = root.GetComponentInChildren<Stage2SettingsUI>(true)?.PresentationSettings(); break;
                case 2: settings = root.GetComponentInChildren<Stage3SettingsUI>(true)?.PresentationSettings(); break;
                case 3: settings = root.GetComponentInChildren<Stage4SettingsUI>(true)?.PresentationSettings(); break;
            }
            if (settings == null) { Debug.LogWarning("Soroka menu: no settings source for " + root.name); continue; }
            var canvas = root.GetComponentInChildren<Canvas>(true);
            if (canvas == null || canvas.GetComponent<RehabMenuSkin>() != null) continue;
            var skin = canvas.gameObject.AddComponent<RehabMenuSkin>();
            skin.Create(canvas, root, 1100, 900);
            skin.BuildSettings(settings, back);
            skin.HideOriginals(canvas);
        }
    }
    private void LateUpdate() { foreach (var update in refresh) update(); }
    private static void BuildMain(GameObject root) {
        var canvas = root.GetComponentInChildren<Canvas>(true);
        if (canvas == null || canvas.GetComponent<RehabMenuSkin>() != null) return;
        var oldButtons = NavigationControls(root);
        var stageButtons = new Navigation[4];
        for (int i = 0; i < 4; i++) {
            string method = "OpenStage" + (i + 1) + "Settings";
            stageButtons[i] = oldButtons.FirstOrDefault(b => HasMethod(b, method));
        }
        if (stageButtons.Any(b => b == null)) {
            Debug.LogWarning("Soroka menu: stage navigation bindings incomplete; retaining original menu."); return;
        }
        var skin = canvas.gameObject.AddComponent<RehabMenuSkin>();
        skin.Create(canvas, root, 1000, 860);
        skin.Text(skin.panel, "SOROKA  /  HAND REHABILITATION", 40, 30, 840, 30, 19, Accent);
        skin.Text(skin.panel, "Choose your exercise", 40, 76, 900, 58, 42, Ink, true);
        skin.Text(skin.panel, "Select a stage, then adjust the exercise to suit your session.", 40, 139, 920, 35, 22, Muted);
        for (int i = 0; i < 4; i++) {
            var source = stageButtons[i];
            float x = 40 + i%2*470, y = 201 + i/2*238;
            var button = skin.Button(skin.panel, "Stage " + (i+1), x, y, 450, 218, Surface, source.invoke);
            skin.Text(button.transform, "STAGE 0" + (i+1), 25, 20, 300, 27, 18, Accent, true);
            skin.Text(button.transform, Titles[i], 25, 61, 395, 44, 32, Ink, true);
            skin.Text(button.transform, Descriptions[i], 25, 111, 390, 66, 22, Muted);
            skin.Text(button.transform, "Configure  >", 25, 180, 360, 25, 18, Accent);
        }
        var extras = oldButtons.Where(b => !stageButtons.Contains(b) && b.events.GetPersistentEventCount() > 0).ToArray();
        if (extras.Length > 0) {
            int columns = Mathf.Min(3, extras.Length), rows = Mathf.CeilToInt(extras.Length/(float)columns);
            float height = Mathf.Min(54, 125f/rows - 8);
            for (int i=0; i<extras.Length; i++) {
                var source=extras[i];
                var oldLabel=source.source.GetComponentInChildren<TMP_Text>(true);
                string label=oldLabel != null && !string.IsNullOrWhiteSpace(oldLabel.text) ? oldLabel.text : source.source.name;
                if (HasMethod(source,"OnSettingsPressed")) label="Workspace setup";
                float width=(920f-(columns-1)*14)/columns;
                var button=skin.Button(skin.panel,label,40+(i%columns)*(width+14),705+(i/columns)*(height+8),width,height,Control,source.invoke);
                skin.CenterLabel(button,label,20,Ink);
            }
        }
        skin.HideOriginals(canvas);
    }
    private static bool HasMethod(Navigation button, string method) {
        for (int i=0; i<button.events.GetPersistentEventCount(); i++)
            if (button.events.GetPersistentMethodName(i)==method) return true;
        return false;
    }
    private void Create(Canvas canvas, GameObject root, float width, float height) {
        // Scale the Canvas and its original interaction surfaces together, once per generated view.
        canvas.transform.localScale *= WorldSizeMultiplier;
        font=root.GetComponentsInChildren<TMP_Text>(true).Select(t=>t.font).FirstOrDefault(f=>f!=null);
        if (font==null) font=TMP_Settings.defaultFontAsset;
        panel=Rect(canvas.transform,"Soroka polished menu",0,0,width,height);
        panel.anchorMin=panel.anchorMax=panel.pivot=new Vector2(.5f,.5f);
        panel.anchoredPosition=Vector2.zero;
        var bounds=((RectTransform)canvas.transform).rect;
        float scale=Mathf.Min(bounds.width/width,bounds.height/height);
        panel.localScale=Vector3.one*Mathf.Max(.01f,scale);
        Image(panel,Background);
    }
    public static RehabMenuSkin CreateScore(GameObject root, TextMeshProUGUI source, int stage) {
        var canvas=root.GetComponentInChildren<Canvas>(true);
        if(canvas==null && source!=null)canvas=source.GetComponentInParent<Canvas>();
        if(canvas==null)return null;
        var existing=canvas.GetComponent<RehabMenuSkin>();
        if(existing!=null)return existing;
        var actions=NavigationControls(root).Where(n=>n.events.GetPersistentEventCount()>0).ToArray();
        var skin=canvas.gameObject.AddComponent<RehabMenuSkin>();
        skin.Create(canvas,root,620,actions.Length>0?350:280);
        skin.scoreHeading=skin.Text(skin.panel,"STAGE 0"+stage+"  /  SESSION SCORE",30,23,560,30,21,Accent,true);
        skin.scoreValue=skin.Text(skin.panel,"0",30,66,560,82,68,Ink,true);
        skin.scoreCaption=skin.Text(skin.panel,"Successful rounds",30,157,560,36,23,Muted);
        var track=Rect(skin.panel,"Success track",30,221,560,10);Image(track,Control);
        skin.scoreFill=Rect(track,"Success fill",0,0,0,10);Image(skin.scoreFill,Accent);
        if(actions.Length>0) {
            float width=(560-12*(actions.Length-1))/(float)actions.Length;
            for(int i=0;i<actions.Length;i++) {
                var a=actions[i];var oldText=a.source.GetComponentInChildren<TMP_Text>(true);
                string label=oldText!=null?oldText.text:"Back to stages";
                var b=skin.Button(skin.panel,label,30+i*(width+12),279,width,48,Control,a.invoke);
                skin.CenterLabel(b,label,20,Ink);
            }
        }
        skin.HideOriginals(canvas);
        return skin;
    }
    public void UpdateScore(int score,int total,bool endless,bool final,int stage) {
        if(scoreValue==null)return;
        scoreHeading.text=final?"SESSION COMPLETE":"STAGE 0"+stage+"  /  SESSION SCORE";
        scoreValue.text=endless?score.ToString():score+" <size=34><color=#AFBED0>/ "+total+"</color></size>";
        scoreCaption.text=endless?"Successful rounds  /  Open session":"Successful rounds out of "+total+" planned";
        scoreFill.parent.gameObject.SetActive(!endless);
        scoreFill.sizeDelta=new Vector2(total>0?560f*Mathf.Clamp01((float)score/total):0,10);
    }
    public void SetScoreVisible(bool visible) { if(panel!=null)panel.gameObject.SetActive(visible); }
    private void HideOriginals(Canvas canvas) {
        foreach (Transform child in canvas.transform) {
            if (child==panel) continue;
            // Keep source controls active for ToggleGroups and serialized UnityEvents.
            var group=child.GetComponent<CanvasGroup>() ?? child.gameObject.AddComponent<CanvasGroup>();
            group.alpha=0f; group.interactable=false; group.blocksRaycasts=false;
        }
        foreach (var update in refresh) update();
    }
    private void BuildSettings(Settings s, UnityAction back) {
        int index=s.stage-1;
        Text(panel,"SOROKA  /  EXERCISE SETTINGS",40,28,710,30,19,Accent);
        Text(panel,"STAGE 0"+s.stage+" / 04",870,28,190,30,19,Muted);
        Text(panel,Titles[index],40,73,950,55,42,Ink,true);
        Text(panel,Descriptions[index],40,133,1000,35,22,Muted);
        Card(40,192,496,337,"Movement");
        Text(panel,"Hand",64,251,440,28,21,Muted);
        Options(s.hands,s.stage==1 ? new[]{"Right","Left","Both*"} : new[]{"Right","Left","Either"},64,288,448,s.stage==1?2:-1);
        Text(panel,"Target distance",64,345,448,28,21,Muted);
        Options(s.distances,new[]{"Near","Medium","Far","Varied"},64,380,448,-1,44);
        Text(panel,"Target size",64,440,448,28,21,Muted);
        Options(s.sizes,new[]{"Small","Medium","Large"},64,476,448, -1, 36);
        Card(560,192,500,337,"Session");
        Switch(s.endless,"Unlimited rounds",584,250,452);
        Range(s.trials,"Rounds","",584,311,452,()=>s.endless==null || !s.endless.isOn,1,false,"Unlimited");
        Switch(s.timed,"Time limit per round",584,394,452);
        Range(s.seconds,"Time limit"," s",584,453,452,()=>s.timed!=null && s.timed.isOn,1, true);
        if (s.stage==4) {
            Card(40,552,496,205,"Path challenge");
            Text(panel,"Ring opening",64,600,448,28,21,Muted);
            Options(s.rings,new[]{"Large","Medium","Small"},64,632,448,-1,36);
            Text(panel,"Path height",64,681,448,26,21,Muted);
            Options(s.heights,new[]{"Low","Medium","High"},64,713,448,-1,34);
        } else {
            Card(40,552,496,205,"How to complete a round");
            string how=s.stage==1 ? "Touch the balloon with a fingertip.\nIf Hold is enabled, maintain contact." :
                s.stage==2 ? "Grasp the orb with your chosen hand.\nIf Hold is enabled, keep your grip." :
                "Grasp the object, move it to the target\narea, and release it inside.";
            Text(panel,how,64,606,448,98,22,Ink);
            Text(panel,s.stage==1 ? "*Both hands is not available for this stage." : "Take your time and use a comfortable range.",64,714,448,31,17,Muted);
        }
        Card(560,552,500,205,s.stage<3 ? "Interaction" : "Completion");
        if (s.stage<3) {
            Switch(s.hold,s.stage==1?"Hold contact to pop":"Hold grip to collect",584,607,452);
            Range(s.holdSeconds,"Hold duration"," s",584,672,452,()=>s.hold!=null && s.hold.isOn,.1f);
        } else {
            Text(panel,s.stage==3 ? "A round finishes when the object is\nreleased in the target area." : "Pass through every ring in order,\nthen release the object at the target.",584,613,452,96,22,Ink);
            Text(panel,"Use Unlimited rounds for an open-ended session.",584,720,452,28,17,Muted);
        }
        var backButton=Button(panel,"Back",40,811,176,58,Control,back);CenterLabel(backButton,"<  Stages",22,Ink);
        var reset=Button(panel,"Reset",232,811,224,58,Control,()=>s.reset());CenterLabel(reset,"Reset defaults",22,Ink);
        var start=Button(panel,"Start",746,811,314,58,Accent,()=>s.start());CenterLabel(start,"Start exercise  >",24,Background,true);
        var summary=Text(panel,"",40,772,1010,25,18,Muted);
        refresh.Add(()=> {
            string rounds=s.endless!=null && s.endless.isOn ? "Unlimited rounds" : Mathf.RoundToInt(s.trials!=null?s.trials.value:10)+" rounds";
            string time=s.timed!=null && s.timed.isOn && s.seconds!=null ? "  /  "+s.seconds.value.ToString("0")+" s per round" : "  /  No time limit";
            summary.text=rounds+time;
        });
    }
    private void Card(float x,float y,float w,float h,string title) {
        Image(Rect(panel,title,x,y,w,h),Surface);
        Text(panel,title,x+24,y+17,w-48,32,24,Ink,true);
    }
    private void Options(Toggle[] sources,string[] labels,float x,float y,float width,int unavailable=-1,float height=48) {
        if (sources==null) return;
        float itemWidth=(width-(labels.Length-1)*8)/labels.Length;
        for (int i=0;i<labels.Length;i++) {
            var source=i<sources.Length?sources[i]:null;
            var button=Button(panel,labels[i],x+i*(itemWidth+8),y,itemWidth,height,Control,()=>{
                if(source==null)return;
                source.isOn=true;
                foreach(var other in sources)if(other!=null && other!=source)other.isOn=false;
            });
            var label=CenterLabel(button,labels[i],20,Ink);
            var selectedMark=Image(Rect(button.transform,"Selected",12,height-4,itemWidth-24,3),Accent);
            bool available=source!=null && i!=unavailable;
            refresh.Add(()=>{
                bool chosen=source!=null && source.isOn;
                button.interactable=available;
                SetColors(button,chosen?Selected:Control);
                label.color=available?Ink:Muted;
                selectedMark.enabled=chosen;
            });
        }
    }
    private void Switch(Toggle source,string title,float x,float y,float width) {
        Text(panel,title,x,y+5,width-116,34,21,Ink);
        var button=Button(panel,title,x+width-100,y,100,44,Control,()=>{if(source!=null)source.isOn=!source.isOn;});
        var label=CenterLabel(button,"OFF",18,Ink,true);
        refresh.Add(()=>{
            bool on=source!=null && source.isOn;
            button.interactable=source!=null;
            SetColors(button,on?Selected:Control);
            label.text=on?"ON":"OFF";
        });
    }
    private void Range(Slider source,string title,string unit,float x,float y,float width,Func<bool> enabled,float step,bool compact=false,string inactiveLabel="Off") {
        var label=Text(panel,title,x,y,width-140,27,20,Muted);
        var value=Text(panel,"",x+width-135,y,135,27,21,Ink,true);value.alignment=TextAlignmentOptions.TopRight;
        float top=y+(compact?29:36);
        var minus=Button(panel,"Decrease "+title,x,top,44,34,Control,()=>{if(source!=null)source.value-=step;});var minusLabel=CenterLabel(minus,"-",24,Ink);
        var plus=Button(panel,"Increase "+title,x+width-44,top,44,34,Control,()=>{if(source!=null)source.value+=step;});var plusLabel=CenterLabel(plus,"+",24,Ink);
        var rect=Rect(panel,title+" slider",x+58,top,width-116,34);
        var hit=Image(rect,Color.clear);hit.raycastTarget=true;
        var slider=rect.gameObject.AddComponent<Slider>();
        var track=Rect(rect,"Track",0,13,width-116,8);Image(track,Control);
        var fillArea=Rect(rect,"Fill Area",0,13,width-116,8);
        var fill=Rect(fillArea,"Fill",0,0,width-116,8);Image(fill,Accent);
        fill.anchorMin=Vector2.zero;fill.anchorMax=Vector2.one;
        fill.pivot=new Vector2(.5f,.5f);fill.anchoredPosition=Vector2.zero;fill.sizeDelta=Vector2.zero;
        var handleArea=Rect(rect,"Handle Area",0,0,width-116,34);
        var handle=Rect(handleArea,"Handle",0,0,24,30);var handleImage=Image(handle,Ink);
        handle.anchorMin=new Vector2(0,0);handle.anchorMax=new Vector2(0,1);
        handle.pivot=new Vector2(.5f,.5f);handle.anchoredPosition=Vector2.zero;handle.sizeDelta=new Vector2(24,0);
        slider.fillRect=fill;slider.handleRect=handle;slider.targetGraphic=handleImage;
        slider.direction=Slider.Direction.LeftToRight;
        slider.minValue=source!=null?source.minValue:0;slider.maxValue=source!=null?source.maxValue:1;
        slider.wholeNumbers=source!=null && source.wholeNumbers;
        slider.onValueChanged.AddListener(v=>{if(source!=null)source.value=v;});
        SetColors(slider,Ink);
        var group=rect.gameObject.AddComponent<CanvasGroup>();
        refresh.Add(()=>{
            bool active=source!=null && enabled();
            slider.interactable=minus.interactable=plus.interactable=active;
            group.alpha=active?1:.3f;
            label.color=active?Muted:Color.Lerp(Surface,Muted,.6f);
            if(source!=null)slider.SetValueWithoutNotify(source.value);
            value.text=active && source!=null ? source.value.ToString(step<1?"0.0":"0")+unit : inactiveLabel;
            value.color=active?Ink:Muted;
            minusLabel.color=plusLabel.color=active?Ink:Color.Lerp(Control,Muted,.5f);
        });
    }
    private static Color Hex(string value) { ColorUtility.TryParseHtmlString("#"+value,out var color);return color; }
    private static RectTransform Rect(Transform parent,string name,float x,float y,float width,float height) {
        var go=new GameObject(name,typeof(RectTransform));go.layer=parent.gameObject.layer;
        var rt=(RectTransform)go.transform;rt.SetParent(parent,false);
        rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(0,1);
        rt.anchoredPosition=new Vector2(x,-y);rt.sizeDelta=new Vector2(width,height);return rt;
    }
    public static Sprite Rounded() {
        if(rounded!=null)return rounded;
        const int size=64;const float radius=14;
        var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);texture.name="Soroka UI rounded corners";
        texture.filterMode=FilterMode.Bilinear;texture.wrapMode=TextureWrapMode.Clamp;
        var pixels=new Color[size*size];
        for(int y=0;y<size;y++)for(int x=0;x<size;x++) {
            float dx=Mathf.Max(Mathf.Abs(x-(size-1)*.5f)-(size*.5f-radius),0);
            float dy=Mathf.Max(Mathf.Abs(y-(size-1)*.5f)-(size*.5f-radius),0);
            pixels[y*size+x]=new Color(1,1,1,Mathf.Clamp01(radius-Mathf.Sqrt(dx*dx+dy*dy)));
        }
        texture.SetPixels(pixels);texture.Apply(false,true);
        rounded=Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(16,16,16,16));
        return rounded;
    }
    private static Image Image(RectTransform rect,Color color) {
        var image=rect.gameObject.AddComponent<Image>();image.sprite=Rounded();image.type=UnityEngine.UI.Image.Type.Sliced;
        image.color=color;image.raycastTarget=false;return image;
    }
    private Button Button(Transform parent,string name,float x,float y,float width,float height,Color color,UnityAction action) {
        var rect=Rect(parent,name,x,y,width,height);var graphic=Image(rect,Color.white);graphic.raycastTarget=true;
        var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=graphic;button.onClick.AddListener(action);
        SetColors(button,color);return button;
    }
    private static void SetColors(Selectable selectable,Color color) {
        var colors=selectable.colors;
        colors.normalColor=color;colors.highlightedColor=Color.Lerp(color,Color.white,.16f);
        colors.pressedColor=Color.Lerp(color,Accent,.25f);colors.selectedColor=colors.highlightedColor;
        colors.disabledColor=Color.Lerp(Control,Background,.45f);colors.colorMultiplier=1;colors.fadeDuration=.1f;
        if(selectable.colors!=colors)selectable.colors=colors;
    }
    private TMP_Text CenterLabel(Button button,string value,float size,Color color,bool bold=false) {
        var rt=(RectTransform)button.transform;
        var text=Text(rt,value,8,0,rt.sizeDelta.x-16,rt.sizeDelta.y,size,color,bold);
        text.alignment=TextAlignmentOptions.Center;return text;
    }
    private TMP_Text Text(Transform parent,string value,float x,float y,float width,float height,float size,Color color,bool bold=false) {
        var text=Rect(parent,value,x,y,width,height).gameObject.AddComponent<TextMeshProUGUI>();
        text.font=font;text.text=value;text.fontSize=size*1.14f;text.color=color;text.raycastTarget=false;
        text.fontStyle=bold?FontStyles.Bold:FontStyles.Normal;text.alignment=TextAlignmentOptions.TopLeft;
        text.enableWordWrapping=true;text.overflowMode=TextOverflowModes.Ellipsis;
        text.enableAutoSizing=true;text.fontSizeMax=size*1.14f;text.fontSizeMin=size;
        text.margin=Vector4.zero;return text;
    }
}
