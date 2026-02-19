// using BridgeWE;
using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;
using HarmonyLib;
using ElevatedTramStationEnhancedVisual.BridgeWE;
using ElevatedTramStationEnhancedVisual.Systems;
using ElevatedTramStationEnhancedVisual.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using Unity.Entities;
using static ElevatedTramStationEnhancedVisual.Settings;

namespace ElevatedTramStationEnhancedVisual
{
    public class Mod : IMod
    {
        public static ILog log = LogManager.GetLogger($"{nameof(ElevatedTramStationEnhancedVisual)}.{nameof(Mod)}").SetShowsErrorsInUI(false);
        public static readonly BindingFlags allFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly | BindingFlags.GetField | BindingFlags.GetProperty;
        public static Settings m_Setting;

        public void OnLoad(UpdateSystem updateSystem)
        {
            // log.Info(nameof(OnLoad));
            Console.WriteLine($"[ElevatedTramStationEnhancedVisual] OnLoad called! Simplest version."); 
            log.Info($"[ElevatedTramStationEnhancedVisual] OnLoad executing...");

            try {
                if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
                    Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Current mod asset at {asset.path}"); // Log to console too
            } catch (Exception e) { Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Error getting asset: {e}"); }

            try {
                m_Setting = new Settings(this);
                m_Setting.RegisterInOptionsUI();
                Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Settings registered in UI");
            } catch (Exception e) { Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Error registering settings: {e}"); }
            
            try {
                GameManager.instance.localizationManager.AddSource("en-US", new LocaleEn(m_Setting));
                Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Locale source added");
            } catch (Exception e) { Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Error adding locale: {e}"); }

            try {
                AssetDatabase.global.LoadSettings(nameof(ElevatedTramStationEnhancedVisual), m_Setting, new Settings(this));
                Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Settings loaded from AssetDatabase");
            } catch (Exception e) { Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Error loading settings: {e}"); }

            var bw = new BackgroundWorker();
            bw.DoWork += DeleteOldFiles;
            bw.RunWorkerAsync();
            Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Background worker started");

            GameManager.instance.RegisterUpdater(DoWhenLoaded);
            Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Updater registered - Testing File/Patch Logic");
        }

        private static void DeleteOldFiles(object sender, DoWorkEventArgs e)
        {
            FileUtils.DeleteOldFiles();
        }

        private bool DoWhenLoaded()
        {
            Console.WriteLine($"[ElevatedTramStationEnhancedVisual] DoWhenLoaded executing...");
            log.Info($"Loading patches & Registering WE files");

            bool patchesResult = DoPatches();
            Console.WriteLine($"[ElevatedTramStationEnhancedVisual] DoPatches result: {patchesResult}");
            
            if (patchesResult)
            {
                RegisterFilesToWe();
                return true; 
            }
            return false;
        }

        private static void RegisterFilesToWe()
        {
            Console.WriteLine("[ElevatedTramStationEnhancedVisual] RegisterFilesToWe starting...");
            var modInfo = GameManager.instance.modManager.FirstOrDefault(x => x.asset.assembly == typeof(Mod).Assembly);
            if (modInfo == null)
            {
                log.Error("Could not find mod info for assembly! Skipping WE registration.");
                Console.WriteLine("[ElevatedTramStationEnhancedVisual] ERROR: Mod info not found!");
                return;
            }
            if (modInfo.asset == null) {
                Console.WriteLine("[ElevatedTramStationEnhancedVisual] ERROR: modInfo.asset is null!"); // CRITICAL CHECK
                return;
            }
            if (modInfo.asset.path == null) {
                Console.WriteLine("[ElevatedTramStationEnhancedVisual] ERROR: modInfo.asset.path is null!"); // CRITICAL CHECK
                return;
            }

            string modPath;
            try {
                 modPath = Path.GetDirectoryName(modInfo.asset.path);
                 Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Determined mod path: {modPath}");
            } catch (Exception ex) {
                 Console.WriteLine($"[ElevatedTramStationEnhancedVisual] CRASH in Path.GetDirectoryName: {ex}");
                 return;
            }

            if (string.IsNullOrEmpty(modPath)) {
                log.Error("Mod path is null or empty!");
                Console.WriteLine("[ElevatedTramStationEnhancedVisual] ERROR: Mod path empty!");
                return;
            }

            // Fonts first (My Custom Logic)
            try {
                var fontsDirectory = Path.Combine(modPath, "fonts");
                if (!Directory.Exists(fontsDirectory)) fontsDirectory = Path.Combine(modPath, "Resources", "fonts");
                Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Checking fonts dir: {fontsDirectory}");

                if (Directory.Exists(fontsDirectory))
                {
                    log.Info($"Registering fonts from: {fontsDirectory}");
                    Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Registering fonts...");
                    foreach(var f in Directory.GetFiles(fontsDirectory)) log.Info($"Found font: {Path.GetFileName(f)}");
                    WEFontManagementBridge.RegisterModFonts(typeof(Mod).Assembly, fontsDirectory);
                }
                else
                {
                    log.Warn($"Fonts directory not found at {fontsDirectory}");
                    Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Fonts dir not found.");
                }
            } catch (Exception ex) { Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Error in Fonts logic: {ex}"); }

            // Atlases
            try {
                var imagesDirectory = Path.Combine(modPath, "atlases");
                if (!Directory.Exists(imagesDirectory)) imagesDirectory = Path.Combine(modPath, "Resources", "atlases");
                Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Checking atlases dir: {imagesDirectory}");

                if (Directory.Exists(imagesDirectory))
                {
                    var atlases = Directory.GetDirectories(imagesDirectory, "*", SearchOption.TopDirectoryOnly);
                    Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Found {atlases.Length} atlas folders.");
                    foreach (var atlasFolder in atlases)
                    {
                        var atlasName = Path.GetFileName(atlasFolder);
                        Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Registering atlas: {atlasName}");
                        WEImageManagementBridge.RegisterImageAtlas(typeof(Mod).Assembly, atlasName, Directory.GetFiles(atlasFolder, "*.png"));
                    }
                }
            } catch (Exception ex) { Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Error in Atlas logic: {ex}"); }

            // Layouts
            try {
                var localLayoutsDirectory = Path.Combine(modPath, "weLayouts");
                if (!Directory.Exists(localLayoutsDirectory)) localLayoutsDirectory = Path.Combine(modPath, "Resources", "weLayouts");
                Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Checking layouts dir: {localLayoutsDirectory}");
                
                log.Info($"Registering layouts from: {localLayoutsDirectory}");
                Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Registering layouts...");
                WETemplatesManagementBridge.RegisterCustomTemplates(typeof(Mod).Assembly, localLayoutsDirectory);
                WETemplatesManagementBridge.RegisterLoadableTemplatesFolder(typeof(Mod).Assembly, localLayoutsDirectory);
            } catch (Exception ex) { Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Error in Layouts logic: {ex}"); }

            // Settings/Options Bridge
            // ... (rest is probably fine, but let's wrap it broadly)
            try {
                var dataSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystemManaged<ETSEV_SettingSystem>();
                // ... (abbreviate edit to just wrap the whole thing or leave as is if reliable)

            WEModuleOptionsBridge.CreateBuilder(typeof(Mod).Assembly, "ElevatedTramStationEnhancedVisual.weOptions")
                .Dropdown("SubwayLineIndicatorShape",
                    () => dataSystem.SubwayLineIndicatorShape.ToString(),
                    x =>
                    {
                        log.DebugFormat("Setting SubwayLineIndicatorShape to {0}", x);
                        dataSystem.SubwayLineIndicatorShape = Enum.TryParse<LineIndicatorShapeOptions>(x, out var result) ? result : LineIndicatorShapeOptions.Square;
                    },
                    () => Enum.GetNames(typeof(LineIndicatorShapeOptions)).ToDictionary(x => x, x => $"ElevatedTramStationEnhancedVisual.weOptions[LineIndicatorShapeOptions.{x}]"))
                .Dropdown("TrainLineIndicatorShape",
                    () => dataSystem.TrainLineIndicatorShape.ToString(),
                    x =>
                    {
                        log.DebugFormat("Setting TrainLineIndicatorShape to {0}", x);
                        dataSystem.TrainLineIndicatorShape = Enum.TryParse<LineIndicatorShapeOptions>(x, out var result) ? result : LineIndicatorShapeOptions.Square;
                    },
                    () => Enum.GetNames(typeof(LineIndicatorShapeOptions)).ToDictionary(x => x, x => $"ElevatedTramStationEnhancedVisual.weOptions[LineIndicatorShapeOptions.{x}]"))
                .Dropdown("BusLineIndicatorShape",
                    () => dataSystem.BusLineIndicatorShape.ToString(),
                    x =>
                    {
                        log.DebugFormat("Setting BusLineIndicatorShape to {0}", x);
                        dataSystem.BusLineIndicatorShape = Enum.TryParse<LineIndicatorShapeOptions>(x, out var result) ? result : LineIndicatorShapeOptions.Diamond;
                    },
                    () => Enum.GetNames(typeof(LineIndicatorShapeOptions)).ToDictionary(x => x, x => $"ElevatedTramStationEnhancedVisual.weOptions[LineIndicatorShapeOptions.{x}]"))
                .Dropdown("TramLineIndicatorShape",
                    () => dataSystem.TramLineIndicatorShape.ToString(),
                    x =>
                    {
                        log.DebugFormat("Setting TramLineIndicatorShape to {0}", x);
                        dataSystem.TramLineIndicatorShape = Enum.TryParse<LineIndicatorShapeOptions>(x, out var result) ? result : LineIndicatorShapeOptions.Pentagon;
                    },
                    () => Enum.GetNames(typeof(LineIndicatorShapeOptions)).ToDictionary(x => x, x => $"ElevatedTramStationEnhancedVisual.weOptions[LineIndicatorShapeOptions.{x}]"))
                .Spacer("______")
                .Dropdown("LineOperatorCity",
                    () => dataSystem.LineOperatorCity.ToString(),
                    x =>
                    {
                        log.DebugFormat("Setting LineOperatorCity to {0}", x);
                        dataSystem.LineOperatorCity = Enum.TryParse<LineOperatorCityOptions>(x, out var result) ? result : LineOperatorCityOptions.Generic;
                    },
                    () => Enum.GetNames(typeof(LineOperatorCityOptions)).ToDictionary(x => x, x => $"ElevatedTramStationEnhancedVisual.weOptions[LineOperatorCityOptions.{x}]"))
                .Dropdown("LineDisplayName",
                    () => dataSystem.LineDisplayName.ToString(),
                    x =>
                    {
                        log.DebugFormat("Setting LineDisplayName to {0}", x);
                        dataSystem.LineDisplayName = Enum.TryParse<LineDisplayNameOptions>(x, out var result) ? result : LineDisplayNameOptions.Generated;
                    },
                    () => Enum.GetNames(typeof(LineDisplayNameOptions)).ToDictionary(x => x, x => $"ElevatedTramStationEnhancedVisual.weOptions[LineDisplayNameOptions.{x}]"))
                .Register();
            } catch (Exception ex) { Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Error in Settings logic: {ex}"); }
        }

        private bool DoPatches()
        {
            try
            {
                if (AppDomain.CurrentDomain.GetAssemblies().SingleOrDefault(assembly => assembly.GetName().Name == "BelzontWE") is Assembly weAssembly)
                {
                    var exportedTypes = weAssembly.ExportedTypes;
                    foreach (var (type, sourceClassName) in new List<(Type, string)>() {
                    (typeof(WEFontManagementBridge), "FontManagementBridge"),
                    (typeof(WEImageManagementBridge), "ImageManagementBridge"),
                    (typeof(WETemplatesManagementBridge), "TemplatesManagementBridge"),
                    (typeof(WERouteFn), "WERouteFn"),
                    (typeof(WEModuleOptionsBridge), "ModuleOptionsBridge")
                })
                    {
                        var targetType = exportedTypes.First(x => x.Name == sourceClassName);
                        foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Static))
                        {
                            var srcMethod = targetType.GetMethod(method.Name, allFlags, null, method.GetParameters().Select(x => x.ParameterType).ToArray(), null);
                            if (srcMethod != null)
                            {
                                Harmony.ReversePatch(srcMethod, new HarmonyMethod(method));
                            }
                            else
                            {
                                log.Warn($"Method not found while patching WE: {targetType.FullName} {srcMethod.Name}({string.Join(", ", method.GetParameters().Select(x => $"{x.ParameterType}"))})");
                            }
                        }
                    }
                }
                else
                {
                    throw new Exception("No WE Found!");
                }
            }
            catch
            {
                log.Error("Write Everywhere dll file required for using this mod! Check if it's enabled.");
                return false;
            }
            return true;
        }

        public void OnDispose()
        {
            log.Info(nameof(OnDispose));
        }

    }
}
