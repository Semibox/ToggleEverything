using Il2Cpp;
using MelonLoader;

[assembly: MelonInfo(typeof(ToggleEverything.MelonLoaderMod.Core), "ToggleEverything", "1.0.0", "Slimaeus", null)]
[assembly: MelonGame("Ved", "Megabonk")]

namespace ToggleEverything.MelonLoaderMod;

public class Core : MelonMod
{
    private const string _mainMenuSceneName = "MainMenu";
    private bool _isInitialized = false;
    public override void OnSceneWasInitialized(int buildIndex, string sceneName)
    {
        if (_isInitialized)
            return;
        if (sceneName == _mainMenuSceneName)
        {
            _isInitialized = true;
            foreach (var weapon in DataManager.Instance.unsortedWeapons)
                weapon.canAlwaysToggle = true;
            foreach (var tome in DataManager.Instance.unsortedTomes)
                tome.canAlwaysToggle = true;
            foreach (var item in DataManager.Instance.unsortedItems)
                item.canAlwaysToggle = true;
            LoggerInstance.Msg("All weapons, tomes, and items can now be toggled at any time.");
        }
    }
}