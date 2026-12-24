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
