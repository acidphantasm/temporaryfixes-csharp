using System;
using TemporaryFixes.Patches;
using TemporaryFixes.VersionCheck;
using BepInEx;

namespace TemporaryFixes
{
    using BepInEx.Logging;

    [BepInPlugin("com.acidphantasm.temporaryfixes", "acidphantasm-temporaryfixes", "4.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource LogSource;
        
        private void Awake()
        {
            LogSource = Logger;
            
            if (!VersionChecker.CheckEftVersion(Logger, Info, Config))
            {
                throw new Exception($"Invalid EFT Version");
            }
            
            new OpticRetricePatch().Enable();
            new OnGameStartedPatch().Enable();
        }
    }
}