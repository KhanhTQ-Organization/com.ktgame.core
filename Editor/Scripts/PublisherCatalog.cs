using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.PackageManager;
using UnityEngine;

namespace com.ktgame.core.editor
{
    [Serializable]
    public sealed class PublisherDefinition
    {
        public string id, displayName, symbol, revenueResource, extensionType;
        public bool useDefaultAds;
    }

    public static class PublisherCatalog
    {
        private static PublisherDefinition[] cached;
        public static IReadOnlyList<PublisherDefinition> All => cached ??= Discover();

        [InitializeOnLoadMethod]
        private static void ObservePackages() =>
            Events.registeredPackages += _ => cached = null;

        internal static void Invalidate() => cached = null;

        private static PublisherDefinition[] Discover()
        {
            var entries = new List<PublisherDefinition>();
            foreach (var package in UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages())
            {
                var path = Path.Combine(package.resolvedPath, "ktgame-publisher.json");
                if (!File.Exists(path)) continue;
                var item = JsonUtility.FromJson<PublisherDefinition>(File.ReadAllText(path));
                if (item == null || string.IsNullOrWhiteSpace(item.id) || string.IsNullOrWhiteSpace(item.displayName) ||
                    (!item.useDefaultAds && (string.IsNullOrWhiteSpace(item.extensionType) || string.IsNullOrWhiteSpace(item.revenueResource))) ||
                    DefineSymbolName.PublisherSymbols.Any(x => (x.Key.ToString() == item.id) != (x.Value == item.symbol)) ||
                    !System.Text.RegularExpressions.Regex.IsMatch(item.symbol ?? "", "^PUBLISHER_[A-Z0-9_]+$") ||
                    entries.Any(x => x.symbol == item.symbol || x.id == item.id))
                    throw new InvalidDataException("Invalid or duplicate publisher in " + path);
                entries.Add(item);
            }
            foreach (var pair in DefineSymbolName.PublisherSymbols)
                if (!entries.Any(x => x.symbol == pair.Value))
                    entries.Add(new PublisherDefinition { id = pair.Key.ToString(), displayName = pair.Key.ToString(), symbol = pair.Value, useDefaultAds = true });
            return entries.OrderBy(x => x.id).ToArray();
        }

        private static bool IsPublisher(string symbol) => symbol.StartsWith("PUBLISHER_", StringComparison.Ordinal);

        public static string[] EffectiveSymbols(NamedBuildTarget target)
        {
            PlayerSettings.GetScriptingDefineSymbols(target, out string[] current);
#if UNITY_6000_0_OR_NEWER
            var active = NamedBuildTarget.FromBuildTargetGroup(BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget));
            if (target.Equals(active))
                return current.Concat(UnityEditor.Build.Profile.BuildProfile.GetActiveBuildProfile()?.scriptingDefines ?? Array.Empty<string>()).Distinct().ToArray();
#endif
            return current;
        }

        public static PublisherDefinition Selected(NamedBuildTarget target)
        {
            var symbols = EffectiveSymbols(target);
            return All.FirstOrDefault(x => symbols.Contains(x.symbol));
        }

        public static void Select(string id, NamedBuildTarget target)
        {
            var selected = All.Single(x => x.id == id);
            PlayerSettings.GetScriptingDefineSymbols(target, out string[] current);
            #if UNITY_6000_0_OR_NEWER
            var active = NamedBuildTarget.FromBuildTargetGroup(BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget));
            var profile = UnityEditor.Build.Profile.BuildProfile.GetActiveBuildProfile();
            if (target.Equals(active) && profile != null && profile.scriptingDefines?.Any(IsPublisher) == true)
            {
                profile.scriptingDefines = profile.scriptingDefines.Where(s => !IsPublisher(s)).ToArray();
                EditorUtility.SetDirty(profile);
            }
#endif
            var updated = current.Where(s => !IsPublisher(s) && s.Length > 0)
                .Append(selected.symbol).Distinct().ToArray();
            PlayerSettings.SetScriptingDefineSymbols(target, updated);
        }
    }

    internal sealed class PublisherMetadataImporter : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            if (imported.Concat(deleted).Concat(moved).Concat(movedFrom).Any(path => path.EndsWith("/ktgame-publisher.json", StringComparison.Ordinal)))
                PublisherCatalog.Invalidate();
        }
    }
}
