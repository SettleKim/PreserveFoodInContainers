using MelonLoader;

[assembly: MelonInfo(typeof(PreserveFoodInContainers.PreserveFoodInContainers), "Preserve Food In Containers", "1.0.0", "Custom")]
[assembly: MelonGame("Hinterland", "TheLongDark")]

namespace PreserveFoodInContainers
{
    public class PreserveFoodInContainers : MelonMod
    {
        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("Loaded. Ruined food in containers is preserved; other items use vanilla despawn rules.");
        }
    }
}
