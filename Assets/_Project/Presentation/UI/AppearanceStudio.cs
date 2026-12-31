using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Object=UnityEngine.Object;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        void AppearanceLink(Action back)
        {
            if(!string.IsNullOrEmpty(save.fixture)) return;
            var row=new VisualElement();
            row.AddToClassList("look-row"); body.Add(row);
            row.Add(Option("Identity","Player identity",()=>Identity(back)));
            row.Add(Option("Appearance",Week.Signed ? "Appearance" : "Customise look",()=>{
                body.Clear(); scroll.scrollOffset=Vector2.zero;
                Studio(body,save.Look,Week.Age,save.parentLookV1,code=>{
                    save.lookV1=code; save.Store(); back();
                },back,false,save.identityV1.style,HomeStrip);
            }));
            row.Add(Option("Wardrobe","Wardrobe",()=>Wardrobe(back)));
        }

        internal static void Studio(VisualElement panel,string initial,int age,string family,
            Action<string> commit,Action cancel,bool exhibition=false,MatchStyle style=default,ClubStrip strip=default)
        {
            string draft=initial;
            int shown=age;
            bool full=false;
            var history=new Stack<string>();
            ProfileText(panel,exhibition ? "TRAINING GROUND    /    EXHIBITION" : $"MY PLAYER    /    {style.Number:00}    RW","city-meta");
            ProfileText(panel,"Make it yours","academy-title");
            var portrait=new Portrait(panel);
            var caption=ProfileText(panel,"","city-tag");

            VisualElement Row()
            {
                var row=new VisualElement();
                row.AddToClassList("look-row"); panel.Add(row);
                return row;
            }
            Button Key(VisualElement row,string id,string title,Action press)
            {
                var key=new Button(press) {name=id,text=title,userData=press};
                row.Add(key);
                return key;
            }
            var parts=new Button[FootballerLook.Parts.Length];
            var view=Row();
            Button zoom=null,preview=null,undo=null;
            zoom=Key(view,"ZoomLook","",()=>{ full=!full; Refresh(); });
            preview=Key(view,"PreviewAge","",()=>{
                shown=shown==age ? (age<25 ? 25 : age<38 ? 38 : 16) : shown==25 && age<25 ? 38 : age;
                Refresh();
            });
            Key(view,"KaiLook","Kai 07",()=>Change(FootballerLook.Kai));
            var tools=Row();
            Key(tools,"ShuffleLook","Randomise",()=>Change(FootballerLook.CareerLook(Guid.NewGuid().ToString("N"))));
            undo=Key(tools,"UndoLook","Undo",()=>{
                if(history.Count>0) { draft=history.Pop(); Refresh(); }
            });
            Key(tools,"ResetLook","Academy",()=>Change(FootballerLook.Original));
            Key(tools,"VeteranLook","Veteran",()=>Change(FootballerLook.Veteran));
            if(FootballerLook.Valid(family))
                Key(panel,"FamilyLook","Use family features",()=>Change(family.Substring(0,3)+draft.Substring(3,4)+family.Substring(7)));

            VisualElement line=null;
            for(int i=0;i<parts.Length;i++)
            {
                if(i%3==0) line=Row();
                int index=i;
                parts[i]=Key(line,"LookPart"+i,"",()=>Change(FootballerLook.Next(draft,index)));
                parts[i].AddToClassList("look-part");
            }
            var actions=Row();
            Key(actions,exhibition ? "MainMenu" : "CancelLook","Cancel",cancel);
            Key(actions,"SaveLook","Save look",()=>commit(draft)).AddToClassList("active");
            ProfileText(panel,"The first trial is at right wing. Styling and age previews leave your stats and date unchanged.","city-job");
            Refresh();

            void Change(string next)
            {
                if(draft==next) return;
                history.Push(draft); draft=next; Refresh();
            }
            void Refresh()
            {
                portrait.Show(draft,shown,full,style,strip:strip);
                caption.text=(shown==age ? "AGE " : "PREVIEW   /   AGE ")+shown+"     ·     Swipe to turn";
                zoom.text=full ? "Face" : "Full body";
                preview.text=shown==age ? "Preview age" : shown==25 && age<25 ? "Preview at 38" : "Current age";
                undo.SetEnabled(history.Count>0);
                for(int i=0;i<parts.Length;i++)
                    parts[i].text=FootballerLook.Parts[i]+"\n"+FootballerLook.Label(draft,i);
            }
        }

        // Render the same rest pose, blend shapes and shader as the match player.
        sealed partial class Portrait
        {
            readonly Camera camera;
            FaceRig rig;
            GameObject model;
            string resource;
            readonly Material kit;
            readonly Transform pivot;
            float focus;
            public Portrait(VisualElement panel,bool card=false,bool conversation=false,bool pair=false)
            {
                if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null) return;
                var image=new Image {name=conversation ? "Reaction" : card ? "ProfileFace" : "LookPreview",
                    scaleMode=card || conversation ? ScaleMode.ScaleAndCrop : ScaleMode.ScaleToFit};
                panel.Add(image);
                var root=new GameObject("Player portrait");
                pivot=root.transform;
                pivot.position=new Vector3(100,0,0);
                kit=new Material(Resources.Load<Shader>("Stadium"));
                kit.SetFloat("_Player",1);
                kit.SetTexture("_KaiSkin",Resources.Load<Texture2D>("KaiSkin"));
                var target=new RenderTexture(pair ? 768 : conversation ? 448 : 640,400,24);
                camera=new GameObject("Portrait camera").AddComponent<Camera>();
                camera.targetTexture=target;
                camera.orthographic=true;
                camera.farClipPlane=6;
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.backgroundColor=conversation ? Color.clear : new Color32(14,73,95,255);
                camera.transform.rotation=Quaternion.Euler(0,180,0);
                image.image=target;
                if(conversation) image.pickingMode=PickingMode.Ignore;
                else if(!card)
                {
                    image.RegisterCallback<PointerDownEvent>(e=>image.CapturePointer(e.pointerId));
                    image.RegisterCallback<PointerMoveEvent>(e=>{
                        if(image.HasPointerCapture(e.pointerId)) pivot.Rotate(0,-e.deltaPosition.x,0);
                    });
                    image.RegisterCallback<PointerUpEvent>(e=>image.ReleasePointer(e.pointerId));
                }
                else
                {
                    image.pickingMode=PickingMode.Ignore;
                    image.schedule.Execute(()=>{ if(camera) camera.enabled=false; }).StartingIn(250);
                }
                image.RegisterCallback<DetachFromPanelEvent>(_=>{
                    if(camera)
                    {
                        camera.enabled=false;
                        camera.targetTexture=null;
                        Object.Destroy(camera.gameObject);
                    }
                    if(root) root.SetActive(false);
                    Object.Destroy(root);
                    Object.Destroy(kit);
                    Object.Destroy(target);
                });
            }
            void Wear(string asset)
            {
                if(model) { model.SetActive(false); Object.Destroy(model); }
                resource=asset;
                var rotation=pivot.rotation;
                pivot.rotation=Quaternion.identity;
                model=Object.Instantiate(Resources.Load<GameObject>("Match/"+asset),pivot,false);
                var skin=model.GetComponentInChildren<SkinnedMeshRenderer>(true);
                Transform Bone(string id)=>Array.Find(skin.bones,b=>b && b.name=="GW_"+id);
                var forward=Vector3.ProjectOnPlane(Bone("ShinL").position-Bone("HipL").position,Vector3.up);
                model.transform.rotation=Quaternion.FromToRotation(forward,Vector3.forward)*model.transform.rotation;
                focus=Bone("Head").position.y+.085f;
                // Imported expressions include a blink. Clear the pose before fitting the face.
                for(int i=0;i<skin.sharedMesh.blendShapeCount;i++) skin.SetBlendShapeWeight(i,0);
                pivot.rotation=rotation;
                rig=new FaceRig(skin,kit);
            }

            public void Show(string code,int age,bool full,MatchStyle style=default,int casual=0,
                string asset=null,bool tide=false,ClubStrip strip=default)
            {
                if(!camera) return;
                asset??=casual>0 ? "Street07" : style.Model(false);
                if(resource!=asset) Wear(asset);
                if(asset=="Glasswater07" || asset=="Sleeves07") strip.Apply(kit);
                else default(ClubStrip).Apply(kit);
                kit.SetFloat("_CyanTrim",tide ? 1 : 0);
                rig.Apply(code,age);
                rig.Dress(style,asset=="Street07" ? casual : 0);
                camera.orthographicSize=full ? 1.08f : .285f;
                camera.transform.position=pivot.position+new Vector3(0,full ? .9f : focus,4);
            }
        }
    }
}
