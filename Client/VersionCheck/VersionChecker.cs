using System.Diagnostics;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

namespace TemporaryFixes.VersionCheck;

internal class VersionChecker
    {
        private const int BuildVersion = 40743;

        public static bool CheckEftVersion(ManualLogSource logger, PluginInfo info, ConfigFile config = null)
        {
            var currentVersion = FileVersionInfo.GetVersionInfo(BepInEx.Paths.ExecutablePath).FilePrivatePart;
            var buildVersion = BuildVersion;
            if (currentVersion != buildVersion)
            {
                var errorMessage = $"ERROR: This version of {info.Metadata.Name} v{info.Metadata.Version} was built for Tarkov {buildVersion}, but you are running {currentVersion}. Please download the correct plugin version.";
                logger.LogError(errorMessage);
                Chainloader.DependencyErrors.Add(errorMessage);

                config?.Bind("", "TarkovVersion", "", new ConfigDescription(
                    errorMessage, null, new ConfigurationManagerAttributes
                    {
                        CustomDrawer = ErrorLabelDrawer,
                        ReadOnly = true,
                        HideDefaultButton = true,
                        HideSettingName = true,
                        Category = null
                    }
                ));

                return false;
            }

            return true;
        }

        static void ErrorLabelDrawer(ConfigEntryBase entry)
        {
            var styleNormal = new GUIStyle(GUI.skin.label)
            {
                wordWrap = true,
                stretchWidth = true
            };

            var styleError = new GUIStyle(GUI.skin.label)
            {
                stretchWidth = true,
                alignment = TextAnchor.MiddleCenter,
                normal =
                {
                    textColor = Color.red
                },
                fontStyle = FontStyle.Bold
            };

            GUILayout.BeginVertical();
            GUILayout.Label(entry.Description.Description, styleNormal, GUILayout.ExpandWidth(true));

            GUILayout.Label("Plugin has been disabled!", styleError, GUILayout.ExpandWidth(true));
            GUILayout.EndVertical();
        }

        public struct VersionResponse
        {
            public string Version { get; set; }
        }

#pragma warning disable 0169, 0414, 0649
        internal sealed class ConfigurationManagerAttributes
        {
            public bool? ShowRangeAsPercent;
            public System.Action<ConfigEntryBase> CustomDrawer;
            public CustomHotkeyDrawerFunc CustomHotkeyDrawer;
            public delegate void CustomHotkeyDrawerFunc(ConfigEntryBase setting, ref bool isCurrentlyAcceptingInput);
            public bool? Browsable;
            public string Category;
            public object DefaultValue;
            public bool? HideDefaultButton;
            public bool? HideSettingName;
            public string Description;
            public string DispName;
            public int? Order;
            public bool? ReadOnly;
            public bool? IsAdvanced;
            public System.Func<object, string> ObjToStr;
            public System.Func<string, object> StrToObj;
        }
    }