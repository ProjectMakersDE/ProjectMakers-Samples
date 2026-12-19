using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public sealed class LightingChoice : MonoBehaviour
{
    public Volume lighting;
    public bool allowSSGI = true;
    public bool playerHasOverride;
    public bool playerWantsSSGI;
    public string offlineDefault = "balanced";

    public void Apply(string preset)
    {
        if (!lighting || !lighting.profile.TryGet<GlobalIllumination>(out var gi)) return;
        bool requested = playerHasOverride ? playerWantsSSGI : preset == "quality";
        gi.enable.Override(allowSSGI && requested);
    }

    [ContextMenu("Preview local choice")]
    public void Preview() => Apply(offlineDefault);

    // Call once after the game has initialized the SDK.
    public async System.Threading.Tasks.Task LoadDefaultAsync()
    {
        Preview();
#if HORIZON_SDK
        if (!allowSSGI || playerHasOverride) return;
        try
        {
            string value = await PM.horizOn.Cloud.Manager.RemoteConfigManager.Instance
                .GetString("lighting_profile", offlineDefault, false);
            if (this) Apply(value);
        }
        catch (System.Exception) { if (this) Preview(); }
#else
        await System.Threading.Tasks.Task.CompletedTask;
#endif
    }
}
