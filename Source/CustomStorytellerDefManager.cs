using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace Lilly.CustomStoryteller
{
    public static class CustomStorytellerDefManager
    {
        private static readonly HashSet<string> registered = new HashSet<string>();

        public static void RegisterSavedProfiles()
        {
            foreach (CustomStorytellerProfile profile in CustomStorytellerSettings.Profiles)
                Register(profile);
        }

        public static bool Register(CustomStorytellerProfile profile)
        {
            if (profile == null || string.IsNullOrEmpty(profile.sourceDefName) || string.IsNullOrEmpty(profile.customDefName))
                return false;

            if (registered.Contains(profile.customDefName))
            {
                ApplyProfileMetadata(DefDatabase<StorytellerDef>.GetNamedSilentFail(profile.customDefName), profile);
                return true;
            }

            if (DefDatabase<StorytellerDef>.GetNamedSilentFail(profile.customDefName) != null)
            {
                Log.Error("[Lilly Custom Storyteller] Cannot register clone because Def name is already used: " + profile.customDefName);
                return false;
            }

            StorytellerDef source = DefDatabase<StorytellerDef>.GetNamedSilentFail(profile.sourceDefName);
            if (source == null)
            {
                Log.Warning("[Lilly Custom Storyteller] Source StorytellerDef not found: " + profile.sourceDefName);
                return false;
            }

            StorytellerDef clone = DeepCloneUtility.Clone(source);
            ApplyOverrides(clone, profile);
            clone.defName = profile.customDefName;
            clone.label = string.IsNullOrEmpty(profile.label) ? "Custom " + source.label : profile.label;
            clone.description = string.IsNullOrEmpty(profile.description) ? source.description : profile.description;
            clone.listVisible = profile.visible;
            clone.listOrder = Math.Max(source.listOrder + 1, 10000 + CustomStorytellerSettings.Profiles.IndexOf(profile));
            clone.ResolveDefNameHash();
            clone.ClearCachedData();

            DefDatabase<StorytellerDef>.Add(clone);
            clone.ResolveReferences();
            registered.Add(clone.defName);
            return true;
        }

        public static void ApplyProfileMetadata(StorytellerDef def, CustomStorytellerProfile profile)
        {
            if (def == null || profile == null) return;
            def.label = string.IsNullOrEmpty(profile.label) ? def.label : profile.label;
            def.description = string.IsNullOrEmpty(profile.description) ? def.description : profile.description;
            def.listVisible = profile.visible;
            def.ClearCachedData();
        }

        public static bool IsRegistered(string defName) { return registered.Contains(defName); }

        public static void SaveFieldOverride(CustomStorytellerProfile profile, string path, string value)
        {
            if (profile == null || string.IsNullOrEmpty(path)) return;
            if (profile.fieldOverrides == null) profile.fieldOverrides = new List<StorytellerFieldOverride>();
            StorytellerFieldOverride item = profile.fieldOverrides.Find(x => x != null && x.path == path);
            if (item == null) profile.fieldOverrides.Add(new StorytellerFieldOverride(path, value));
            else item.value = value;
            StorytellerDef clone = DefDatabase<StorytellerDef>.GetNamedSilentFail(profile.customDefName);
            if (clone != null) TryApplyOverride(clone, path, value);
        }

        private static void ApplyOverrides(StorytellerDef clone, CustomStorytellerProfile profile)
        {
            if (profile.fieldOverrides == null) return;
            foreach (StorytellerFieldOverride item in profile.fieldOverrides)
                if (item != null) TryApplyOverride(clone, item.path, item.value);
        }

        private static bool TryApplyOverride(StorytellerDef clone, string path, string value)
        {
            if (clone == null || string.IsNullOrEmpty(path)) return false;
            try
            {
                FieldInfo field;
                object target;
                if (path.StartsWith("def:", StringComparison.Ordinal))
                {
                    field = FindField(typeof(StorytellerDef), path.Substring(4));
                    target = clone;
                }
                else if (path.StartsWith("comp:", StringComparison.Ordinal))
                {
                    string[] parts = path.Split(':');
                    int index;
                    if (parts.Length != 3 || !int.TryParse(parts[1], out index) || index < 0 || index >= clone.comps.Count) return false;
                    target = clone.comps[index];
                    field = FindField(target.GetType(), parts[2]);
                }
                else return false;
                if (field == null || field.IsInitOnly || field.IsStatic) return false;
                object parsed = ParseValue(field.FieldType, value);
                if (parsed == InvalidValue) return false;
                field.SetValue(target, parsed);
                return true;
            }
            catch (Exception ex)
            {
                Log.Warning("[Lilly Custom Storyteller] Could not apply field override '" + path + "': " + ex.Message);
                return false;
            }
        }

        private static readonly object InvalidValue = new object();

        private static object ParseValue(Type type, string value)
        {
            if (type == typeof(string)) return value ?? string.Empty;
            if (type == typeof(bool)) { bool b; return bool.TryParse(value, out b) ? (object)b : InvalidValue; }
            if (type == typeof(int)) { int n; return int.TryParse(value, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out n) ? (object)n : InvalidValue; }
            if (type == typeof(float)) { float n; return float.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out n) ? (object)n : InvalidValue; }
            if (type == typeof(double)) { double n; return double.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out n) ? (object)n : InvalidValue; }
            if (type == typeof(long)) { long n; return long.TryParse(value, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out n) ? (object)n : InvalidValue; }
            if (type.IsEnum) return Enum.Parse(type, value, true);
            if (typeof(Def).IsAssignableFrom(type))
            {
                if (string.IsNullOrEmpty(value)) return null;
                MethodInfo method = typeof(DefDatabase<>).MakeGenericType(type).GetMethod("GetNamedSilentFail", BindingFlags.Public | BindingFlags.Static, null, new Type[] { typeof(string) }, null);
                if (method == null) return InvalidValue;
                object resolved = method.Invoke(null, new object[] { value });
                return resolved == null ? InvalidValue : resolved;
            }
            return InvalidValue;
        }

        public static FieldInfo FindField(Type type, string name)
        {
            for (Type current = type; current != null && current != typeof(object); current = current.BaseType)
            {
                FieldInfo field = current.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                if (field != null) return field;
            }
            return null;
        }
    }

    internal static class DeepCloneUtility
    {
        private static readonly MethodInfo MemberwiseCloneMethod =
            typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);

        public static T Clone<T>(T source)
        {
            return (T)CloneObject(source, new Dictionary<object, object>(ReferenceComparer.Instance), true);
        }

        private static object CloneObject(object source, Dictionary<object, object> visited, bool root = false)
        {
            if (source == null) return null;
            Type type = source.GetType();
            if (type.IsValueType || type.IsPrimitive || type.IsEnum || type == typeof(string) ||
                source is Type || source is Delegate || (source is Def && !root) ||
                source is ModContentPack || source is UnityEngine.Object)
                return source;
            if (visited.TryGetValue(source, out object cached)) return cached;

            if (type.IsArray)
            {
                Array original = (Array)source;
                Array copy = (Array)original.Clone();
                visited[source] = copy;
                for (int i = 0; i < original.Length; i++)
                    copy.SetValue(CloneObject(original.GetValue(i), visited), i);
                return copy;
            }

            if (source is IList sourceList)
            {
                try
                {
                    IList listCopy = (IList)Activator.CreateInstance(type);
                    visited[source] = listCopy;
                    foreach (object item in sourceList)
                        listCopy.Add(CloneObject(item, visited));
                    return listCopy;
                }
                catch
                {
                    // Fall through to memberwise cloning for collections without a public empty constructor.
                }
            }

            object clone = MemberwiseCloneMethod.Invoke(source, null);
            visited[source] = clone;
            for (Type current = type; current != null; current = current.BaseType)
            {
                FieldInfo[] fields = current.GetFields(BindingFlags.Instance | BindingFlags.Public |
                    BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                foreach (FieldInfo field in fields)
                {
                    if (field.IsStatic || field.IsNotSerialized || field.FieldType.IsPointer ||
                        Attribute.IsDefined(field, typeof(UnsavedAttribute), true))
                        continue;
                    try
                    {
                        object value = field.GetValue(source);
                        object copied = CloneObject(value, visited);
                        if (!ReferenceEquals(value, copied)) field.SetValue(clone, copied);
                    }
                    catch
                    {
                        // Keep the original field value if reflection cannot assign it.
                    }
                }
            }
            return clone;
        }

        private sealed class ReferenceComparer : IEqualityComparer<object>
        {
            public static readonly ReferenceComparer Instance = new ReferenceComparer();
            public new bool Equals(object x, object y) { return ReferenceEquals(x, y); }
            public int GetHashCode(object obj) { return System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj); }
        }
    }
}
