using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// Presentation only. All positions use a 1600 x 900 reference canvas.
public sealed class PitWall
{
    const string White="F3FAFF", Mint="CFFF47", Pale="9FBACA", Blue="68DEFF", Ink="0C1825";
    readonly Font regular, italic, heavy;
    readonly RectTransform root;
    readonly Vector3[] line;
    readonly RawImage car, stateBar, activeTab;
    readonly Text timer, state, current, previous, period, info, lapState, hint, link, mode;
    readonly Row[] rows = new Row[3];
    readonly Button connect;
    sealed class Row {
        public RawImage bar, marker, avatar;
        public Text name, label, time, place;
    }
    static Color ColorOf(string hex) {
        ColorUtility.TryParseHtmlString("#" + hex, out var c);
        return c;
    }
    static T Add<T>(string name, RectTransform parent, float x, float y, float w, float h) where T: Graphic {
        var o=new GameObject(name, typeof(RectTransform),typeof(CanvasRenderer),typeof(T));
        var g=o.GetComponent<T>();
        var r=g.rectTransform;
        r.SetParent(parent,false);
        r.anchorMin=r.anchorMax=new Vector2(0,1);
        r.sizeDelta=new Vector2(w,h);
        r.anchoredPosition=new Vector2(x+w/2,-y-h/2);
        g.raycastTarget=false;
        return g;
    }
    static Texture2D Tex(string name) => Resources.Load<Texture2D>("Race/"+name);
    RawImage Box(float x,float y,float w,float h,string color,string texture=null) {
        var o=Add<RawImage>(texture??"Panel",root,x,y,w,h);
        o.color=ColorOf(color);
        if(texture!=null)o.texture=Tex(texture);
        return o;
    }
    Text Label(string s,float x,float y,float w,float h,int size,string color,Font f=null,
               TextAnchor align=TextAnchor.MiddleLeft) {
        var o=Add<Text>(string.IsNullOrEmpty(s)?"Result":s,root,x,y,w,h);
        o.font=f?f:regular;
        o.fontSize=size;o.color=ColorOf(color);o.text=s;o.alignment=align;
        o.supportRichText=false;
        o.resizeTextForBestFit=true;o.resizeTextMinSize=Math.Min(size,20);o.resizeTextMaxSize=size;
        o.horizontalOverflow=HorizontalWrapMode.Wrap;
        return o;
    }
    Button Hit(float x,float y,float w,float h,Action action) {
        var image=Box(x,y,w,h,"FFFFFF00");
        image.raycastTarget=true;
        var btn=image.gameObject.AddComponent<Button>();
        btn.targetGraphic=image;
        btn.navigation=new Navigation{mode=Navigation.Mode.None};
        btn.onClick.AddListener(()=>action());
        return btn;
    }
    public PitWall(Camera camera,WeekRacer game) {
        regular=Resources.Load<Font>("Race/BarlowSemiCondensed-SemiBold");
        italic=Resources.Load<Font>("Race/BarlowSemiCondensed-BoldItalic");
        heavy=Resources.Load<Font>("Race/BarlowSemiCondensed-BlackItalic");
        var canvas=new GameObject("Week Racer | Circuit & standings",typeof(Canvas),typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=2;
        if(!EventSystem.current)new GameObject("Controls",typeof(EventSystem),typeof(StandaloneInputModule));
        root=new GameObject("Race display",typeof(RectTransform)).GetComponent<RectTransform>();
        root.SetParent(canvas.transform,false);
        root.sizeDelta=new Vector2(1600,900);
        Resize(camera);
        Box(0,0,1600,900,"FFFFFF","Shell");
        Label("WEEK",146,22,157,86,67,White,heavy);
        Label("RACER",312,22,175,86,67,Mint,heavy);
        mode=Label("",760,33,356,64,27,Pale,null,TextAnchor.MiddleRight);
        Box(1146,45,2,47,"395364");
        stateBar=Box(1180,54,10,26,Blue);
        state=Label("",1207,34,348,64,31,White,italic);
        Label("01   /   HARBOR RUN",79,176,348,57,38,White,heavy);
        lapState=Label("READY",445,188,140,37,22,Mint,italic,TextAnchor.MiddleRight);
        timer=Label("",600,156,276,88,68,White,heavy,TextAnchor.MiddleRight);
        Box(46,255,864,490,"FFFFFF","Harbor");
        line=Array.ConvertAll(Resources.Load<TextAsset>("Race/Line").text.Trim().Split('\n'), x=>{
            var t=x.Split(',');
            return new Vector3(float.Parse(t[0],CultureInfo.InvariantCulture),
              float.Parse(t[1],CultureInfo.InvariantCulture),float.Parse(t[2],CultureInfo.InvariantCulture));
        });
        car=Box(0,0,68,37,"FFFFFF","Car");Move(0);
        Label("WEEKLY SPRINT",972,165,490,65,48,White,heavy);
        period=Label("",973,224,556,40,25,Pale);
        Box(964,285,562,65,"0C1825");
        activeTab=Box(964,285,281,65,Mint);
        current=Label("1    THIS WEEK",964,283,281,65,28,Ink,italic,TextAnchor.MiddleCenter);
        previous=Label("2    LAST WEEK",1245,283,281,65,28,Pale,italic,TextAnchor.MiddleCenter);
        Hit(964,285,281,65,()=>game.Switch(false));
        Hit(1245,285,281,65,()=>game.Switch(true));
        Label("POS",977,362,59,39,20,Pale);
        Label("DRIVER",1043,362,185,39,20,Pale);
        Label("BEST LAP",1305,362,200,39,20,Pale,null,TextAnchor.MiddleRight);
        for(int i=0;i<rows.Length;i++) {
            int y=407+i*91;
            rows[i]=new Row {
                bar=Box(964,y,562,83,"203648"),
                marker=Box(964,y,6,83,"3A5368"),
                place=Label("",974,y+1,51,75,38,White,heavy,TextAnchor.MiddleCenter),
                avatar=Box(1031,y+10,63,63,"FFFFFF","Pilot0"),
                name=Label("",1105,y,158,80,34,White,italic),
                label=Label("",1267,y,55,80,21,Mint),
                time=Label("",1325,y,181,80,38,White,italic,TextAnchor.MiddleRight)
            };
        }
        info=Label("",975,686,545,53,25,Pale);
        Box(46,821,116,53,Mint);
        Label("SPACE",46,819,116,53,25,Ink,italic,TextAnchor.MiddleCenter);
        hint=Label("Start lap",180,812,550,67,29,White);
        Hit(46,807,645,86,game.ActionKey);
        link=Label("",740,816,813,59,26,Pale,regular,TextAnchor.MiddleRight);
        connect=Hit(740,808,810,80,game.GoLive);
    }
    public void Resize(Camera c) {
        root.localScale=Vector3.one*Mathf.Min(c.pixelWidth/1600f,c.pixelHeight/900f);
    }
    public void SetMode(bool live,bool enabled) {
        mode.text=live?"horizOn   /   SPRINT":"WEEK RACER   /   01";
        stateBar.color=ColorOf(live?Mint:Blue);
        state.text=live?"LIVE STANDINGS":"LOCAL PRACTICE";
        link.text=live?"1 / 2   Change week     ·     Best time wins":enabled?"R   Reset practice     /     L   Connect to horizOn":"1 / 2   Change week     ·     R   Reset practice";
        connect.interactable=enabled&&!live;
    }
    public void Tab(bool prev,string range) {
        activeTab.rectTransform.anchoredPosition=new Vector2((prev?1245:964)+140.5f,-317.5f);
        current.color=ColorOf(prev?Pale:Ink);
        previous.color=ColorOf(prev?Ink:Pale);
        period.text=range;
    }
    public void Note(string message,bool error=false) {
        info.text=message;info.color=ColorOf(error?"FFAB90":Pale);
    }
    public void Move(double seconds) {
        var p=line[(int)(seconds/4*line.Length)%line.Length];
        car.rectTransform.anchoredPosition=new Vector2(p.x+46, -p.y-255);
        car.rectTransform.localRotation=Quaternion.Euler(0,0,-p.z);
        timer.text=seconds.ToString("0.000",CultureInfo.InvariantCulture)+" s";
    }
    public void Lap(string status,string instruction) {
        lapState.text=status; hint.text=instruction;
    }
    public void Results(IList<WeekRacer.Result> results,string driver) {
        for(int i=0;i<rows.Length;i++){
            Row r=rows[i];bool visible=i<results.Count;
            WeekRacer.Result data=visible?results[i]:default;
            bool mine=visible&&data.Name==driver;
            r.bar.color=ColorOf(mine?"334B3C":visible?"203649":"1B2C3B");
            r.marker.color=ColorOf(mine?Mint:"38536A");
            r.place.text=visible?data.Rank.ToString("00"):"–";
            r.place.color=r.time.color=ColorOf(mine?Mint:visible?White:"486070");
            r.name.text=visible?data.Name:"";
            r.label.text=mine?"YOU":"";
            r.avatar.enabled=visible;
            if(visible) r.avatar.texture=Tex("Pilot"+(mine?0:data.Name=="Nova"?1:data.Name=="Rio"?2:3));
            r.time.text=visible?(data.Ms/1000d).ToString("0.000",CultureInfo.InvariantCulture)+" s":"—";
        }
    }
}
