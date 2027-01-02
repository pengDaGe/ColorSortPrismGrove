using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Garden
{
    // A small retained pool. All layout is relative to the phone safe area, top left.
    internal sealed class GlassCanvas
    {
        readonly RectTransform root;
        readonly List<FrostPane> frost=new List<FrostPane>();
        readonly List<GardenGate> gates=new List<GardenGate>();
        readonly List<GardenWindow> windows=new List<GardenWindow>();
        readonly List<PetalIris> irises=new List<PetalIris>();
        int irisCount;
        public void Iris(float opening,float rotation,Color color){
            Item(irises,irisCount++,Full,color).Show(opening,rotation);
        }
        int gateCount,frostCount,windowCount;
        readonly List<Image> images = new List<Image>();
        readonly List<Text> labels = new List<Text>();
        readonly Dictionary<string,Sprite> sprites = new Dictionary<string,Sprite>();
        readonly Font font,rounded,heavy;
        public bool PlayType;
        readonly Canvas canvas;
        int imageCount, textCount, layer;
        Rect safe;
        float scale;
        public float Height { get; private set; }
        public Rect Full {get;private set;}
        public const float Width=390;
        public GlassCanvas(Transform parent,Camera camera)
        {
            var go=new GameObject("Prism Grove",typeof(RectTransform),typeof(Canvas));
            go.transform.SetParent(parent,false);
            root=go.GetComponent<RectTransform>();
            canvas=go.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=camera;canvas.planeDistance=1;
            rounded=Resources.Load<Font>("Nunito");heavy=Resources.Load<Font>("NunitoBlack");
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        public void Layout(Rect safeArea,int width,int height)
        {
            safe=safeArea;
            scale=Mathf.Min(safe.width/Width,safe.height/650);
            Height=Mathf.Min(safe.height/scale,890);
            safe.x+=(safe.width-Width*scale)/2;
            safe.y+=(safe.height-Height*scale)/2;
            safe.height=Height*scale;
            Full=new Rect(-safe.x/scale,(safe.yMax-height)/scale,width/scale,height/scale);
            canvas.scaleFactor=scale;
        }
        public Vector2 Local(Vector2 p)=>new Vector2((p.x-safe.x)/scale,(safe.yMax-p.y)/scale);
        public void Begin(){ irisCount=windowCount=gateCount=frostCount=0;imageCount=0;textCount=0;layer=0; }
        public void End(){
            for(int i=irisCount;i<irises.Count;i++)irises[i].gameObject.SetActive(false);
            for(int i=windowCount;i<windows.Count;i++)windows[i].gameObject.SetActive(false);
            for(int i=gateCount;i<gates.Count;i++)gates[i].gameObject.SetActive(false);
            for(int i=frostCount;i<frost.Count;i++)frost[i].gameObject.SetActive(false);
            for(int i=imageCount;i<images.Count;i++)images[i].gameObject.SetActive(false);
            for(int i=textCount;i<labels.Count;i++)labels[i].gameObject.SetActive(false);
        }
        T Item<T>(List<T> pool,int index,Rect rect,Color color) where T:Graphic
        {
            if(index==pool.Count){
                var o=new GameObject(typeof(T).Name,typeof(RectTransform),typeof(CanvasRenderer),typeof(T));
                o.transform.SetParent(root,false);
                var g=o.GetComponent<T>();g.raycastTarget=false;pool.Add(g);
                g.rectTransform.anchorMin=g.rectTransform.anchorMax=g.rectTransform.pivot=Vector2.up;
            }
            var el=pool[index];if(!el.gameObject.activeSelf)el.gameObject.SetActive(true);el.color=color;
            var tr=el.rectTransform;
            if(tr.GetSiblingIndex()!=layer)tr.SetSiblingIndex(layer);
            layer++;
            tr.anchoredPosition=new Vector2(rect.x-Full.x,Full.y-rect.y);
            tr.sizeDelta=rect.size;
            return el;
        }
        public void Panes(Rect rect,int chapter,int lit,float light,float alpha){
            Item(windows,windowCount++,rect,Color.white).Show(chapter,lit,light,alpha);
        }
        public void Gate(Rect rect,float elapsed){
            Item(gates,gateCount++,rect,Color.white).Show(elapsed);
        }
        public void Ice(Rect rect,int capacity,float elapsed){
            Item(frost,frostCount++,rect,Color.white).Show(capacity,elapsed);
        }
        public void ImageAt(string name,Rect rect,Color color,float tilt=0)
        {
            if(!sprites.TryGetValue(name,out var sprite)){
                var tex=Resources.Load<Texture2D>("Glass/"+name);
                var border=name=="PlayTray"?Vector4.one*84:name=="Panel"?Vector4.one*51:Vector4.zero;
                sprite=Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,border);
                sprites[name]=sprite;
            }
            var im=Item(images,imageCount++,rect,color);
            var tr=im.rectTransform;
            tr.localRotation=Quaternion.Euler(0,0,-tilt);
            if(tilt!=0){
                Vector3 tip=new Vector3(rect.width*.105f,-rect.height*.24f);
                tr.anchoredPosition+=(Vector2)(tip-tr.localRotation*tip);
            }
            im.sprite=sprite;im.type=name=="Panel"||name=="PlayTray"?Image.Type.Sliced:Image.Type.Simple;
            im.pixelsPerUnitMultiplier=name=="PlayTray"?4:6;
        }
        public void Label(string text,Rect rect,int size,Color color,bool bold=true,TextAnchor align=TextAnchor.MiddleCenter)
        {
            var l=Item(labels,textCount++,rect,color);
            l.font=PlayType?(size>=18?heavy:rounded):font;l.fontStyle=!PlayType&&bold?FontStyle.Bold:FontStyle.Normal;
            l.fontSize=size;l.alignment=align;l.supportRichText=false;
            l.horizontalOverflow=HorizontalWrapMode.Wrap;l.verticalOverflow=VerticalWrapMode.Overflow;
            l.text=text;
        }
        public void Dispose(){foreach(var s in sprites.Values)Object.Destroy(s);}
    }
}
