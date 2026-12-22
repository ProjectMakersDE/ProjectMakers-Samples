using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;
#if HORIZON_LIVE
using PM.horizOn.Cloud.Core;
using PM.horizOn.Cloud.Manager;
using PM.horizOn.Cloud.Enums;
#endif

/// Start an empty scene. This sample creates the track, UI and camera at runtime.
public sealed class WeekRacer : MonoBehaviour {
    public readonly struct Result {
        public readonly string Name;
        public readonly long Ms, Rank;
        public Result(string name,long ms,long rank) {Name=name; Ms=ms; Rank=rank;}
    }
    const string Key="sprint";
    public static WeekRacer Game { get; private set; }
    public Camera View { get; private set; }
    public bool Busy { get; private set; }
    public bool Online { get; private set; }
    public bool Running { get; private set; }
    public bool Previous { get; private set; }
    public long LastLap { get; private set; }
    public string StartUtc { get; private set; }
    public string EndUtc { get; private set; }
    public string Status { get; private set; }
    public string Driver { get; private set; }="Ace";
    public readonly List<Result> Rows=new List<Result>();
    public double Elapsed => Time.realtimeSinceStartupAsDouble-started;
    PitWall ui;
    double started;
    long best;
#if HORIZON_LIVE
    const bool CanConnect=true;
#else
    const bool CanConnect=false;
#endif
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){
        foreach(var c in Camera.allCameras)c.enabled=false;
        Game=new GameObject("Week Racer").AddComponent<WeekRacer>();
        Game.Build();
    }
    void Build(){
        View=gameObject.AddComponent<Camera>();
        View.orthographic=true;
        View.clearFlags=CameraClearFlags.SolidColor;
        View.backgroundColor=new Color(.035f,.055f,.08f);
        View.allowHDR=false;
        View.allowMSAA=false;
        ui=new PitWall(View,this);
        ui.SetMode(false,CanConnect);
        Switch(false);
    }
    void Update(){
        ui.Resize(View);
        if(Busy)return;
        if(Running){
            ui.Move(Elapsed);
            if(Elapsed>=4)ui.Lap("FINISH","Stop now!");
            if(Input.GetKeyDown(KeyCode.Space)||Elapsed>4.8)ActionKey();
            return;
        }
        if(Input.GetKeyDown(KeyCode.Space))ActionKey();
        else if(Input.GetKeyDown(KeyCode.Alpha1))Switch(false);
        else if(Input.GetKeyDown(KeyCode.Alpha2))Switch(true);
        else if(!Online&&Input.GetKeyDown(KeyCode.R)){
            best=0;ui.Move(0);ui.Lap("READY","Start lap");Switch(false);
        }
        else if(Input.GetKeyDown(KeyCode.L))GoLive();
    }
    public void ActionKey(){
        if(Busy)return;
        if(!Running){
            started=Time.realtimeSinceStartupAsDouble;
            Running=true;
            ui.Lap("RACING","Stop at the line   /   4.000 – 4.800 s");
            return;
        }
        var seconds=Elapsed;
        Running=false;ui.Move(seconds);
        LastLap=(long)Math.Round(seconds*1000);
        if(LastLap<4000||LastLap>4800){
            ui.Lap("MISSED","Retry   /   Stop at 4.000 – 4.800 s");
            return;
        }
        ui.Lap("FINISHED","Race again");
        if(!Online){
            best=best==0?LastLap:Math.Min(LastLap,best);
            Switch(false);return;
        }
#if HORIZON_LIVE
        Request(false,false,LastLap);
#endif
    }
    void Note(string s,bool error=false){Status=s;ui.Note(s,error);}
    public void Switch(bool previous){
        if(Busy||Running)return;
#if HORIZON_LIVE
        if(Online){Request(previous,false,0);return;}
#endif
        Previous=previous;
        Rows.Clear();
        if(previous){
            Rows.Add(new Result("Nova",4030,1));Rows.Add(new Result("Ace",4120,2));Rows.Add(new Result("Rio",4270,3));
        }else{
            Rows.Add(new Result("Rio",4180,0));Rows.Add(new Result("Nova",4250,0));
            if(best>0)Rows.Add(new Result("Ace",best,0));
            Rows.Sort((a,b)=>a.Ms.CompareTo(b.Ms));
            for(int i=0;i<Rows.Count;i++)
                Rows[i]=new Result(Rows[i].Name,Rows[i].Ms,i>0&&Rows[i].Ms==Rows[i-1].Ms?Rows[i-1].Rank:i+1);
        }
        ui.Tab(previous,"Practice   /   "+(previous?"Previous week":"Current week"));
        ui.Results(Rows,Driver);
        Note(previous?"Archived practice times":"Practice times   /   Lower wins");
    }
    public void GoLive(){
#if HORIZON_LIVE
        if(!Busy&&!Running&&!Online)Request(false,true,0);
#endif
    }
#if HORIZON_LIVE
    static string DateLabel(string value) {
        return DateTimeOffset.TryParse(value,CultureInfo.InvariantCulture,DateTimeStyles.AssumeUniversal,out var stamp)
            ?stamp.UtcDateTime.ToString("dd MMM HH:mm",CultureInfo.InvariantCulture):"";
    }
    // Serialize the submit and read. Never show an old table while the new query is pending.
    async void Request(bool prev,bool connect,long lap){
        Busy=true;Previous=prev;Rows.Clear();StartUtc=EndUtc=null;
        ui.Tab(prev,"Weekly   /   UTC");ui.Results(Rows,Driver);
        Note(connect?"Connecting…":lap>0?"Saving lap…":"Reading standings…");
        try{
            if(connect){
                if(!HorizonApp.IsInitialized&&!HorizonApp.Initialize()){Note("Check SDK configuration",true);return;}
                if(!await new HorizonServer().Connect()){Note("Connection failed   /   Retry with L",true);return;}
                var user=UserManager.Instance;
                if(!user.IsSignedIn&&!await user.QuickSignInAnonymous("Ace")){Note("Guest sign-in failed",true);return;}
                Driver=user.CurrentUser.DisplayName;
                Online=true;ui.SetMode(true,true);ui.Move(0);ui.Lap("READY","Start lap");
            }
            var board=LeaderboardManager.Instance;
            if(lap>0&&!await board.SubmitScore(lap,boardKey:Key)){
                Note("Lap rejected   /   "+board.LastErrorCode,true);return;
            }
            var period=prev?LeaderboardPeriod.Previous:LeaderboardPeriod.Current;
            var list=await board.GetTop(3,useCache:false,boardKey:Key,period:period);
            if(list==null){
                if(prev&&board.LastErrorCode=="NO_PREVIOUS_PERIOD")Note("No previous week yet");
                else Note("Read failed   /   "+board.LastErrorCode,true);
                return;
            }
            StartUtc=board.LastPeriod?.start;
            EndUtc=board.LastPeriod?.end;
            var start=DateLabel(StartUtc);
            var end=DateLabel(EndUtc);
            ui.Tab(prev,(start!=""?start+"   –   ":"Ends   ")+end+"   UTC");
            foreach(var r in list)Rows.Add(new Result(r.username,r.score,r.position));
            ui.Results(Rows,Driver);
            Note(list.Count==0?"No laps yet   /   Be the first":prev?"Previous results   /   Read only":"Server results   /   Lower wins");
        }catch(Exception ex){Note("Request failed   /   "+ex.GetType().Name,true);}
        finally{Busy=false;}
    }
#endif
}
