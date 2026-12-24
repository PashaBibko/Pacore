using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Pacore.Editor.Windows
{
    // Saves the arguments entered in the Inspector Functions Window so they survive domain reloads and editor restarts.
    // Kept per project and per user under UserSettings/, which is not committed to version control.
    [FilePath("UserSettings/PacoreInspectorFunctionArguments.asset", FilePathAttribute.Location.ProjectFolder)]
    internal class InspectorFunctionArgumentStore : ScriptableSingleton<InspectorFunctionArgumentStore>
    {
        [Serializable]
        private class Entry
        {
            public string Key;
            public List<string> Values = new();
        }

        [SerializeField] private List<Entry> Entries = new();

        // Returns null if the component has no stable identity (e.g. it lives in a scene that was never saved,
        // or was created at runtime), in which case its arguments are only kept until the next domain reload
        public static string GetKey(Component component, MethodInfo method)
        {
            GlobalObjectId id = GlobalObjectId.GetGlobalObjectIdSlow(component);
            if (id.identifierType == 0 || id.assetGUID.Empty())
                return null;

            // Include the parameter types so overloads are kept apart and a changed signature discards old values
            string parameters = string.Join(",", method.GetParameters().Select(p => p.ParameterType.FullName));
            return $"{id}|{method.DeclaringType?.FullName}.{method.Name}({parameters})";
        }

        public bool TryLoad(string key, ParameterInfo[] parameters, object[] arguments)
        {
            Entry entry = Entries.Find(e => e.Key == key);
            if (entry == null || entry.Values.Count != parameters.Length)
                return false;

            // Values that fail to parse keep whatever default is already in the array
            for (int i = 0; i < parameters.Length; i++)
            {
                if (TryDeserialize(parameters[i].ParameterType, entry.Values[i], out object value))
                    arguments[i] = value;
            }

            return true;
        }

        public void Store(string key, ParameterInfo[] parameters, object[] arguments)
        {
            Entry entry = Entries.Find(e => e.Key == key);
            if (entry == null)
            {
                entry = new Entry { Key = key };
                Entries.Add(entry);
            }

            entry.Values = parameters.Select((p, i) => Serialize(p.ParameterType, arguments[i])).ToList();
            Save(true);
        }

        public void Clear()
        {
            Entries.Clear();
            Save(true);
        }

        private static string Serialize(Type type, object value)
        {
            switch (value)
            {
                case null:
                    return string.Empty;

                case int i:
                    return i.ToString(CultureInfo.InvariantCulture);

                case float f:
                    return f.ToString("R", CultureInfo.InvariantCulture);

                case bool b:
                    return b ? "true" : "false";

                case Vector2 v2:
                    return string.Join(";", Format(v2.x), Format(v2.y));

                case Vector3 v3:
                    return string.Join(";", Format(v3.x), Format(v3.y), Format(v3.z));

                case Enum e:
                    return e.ToString();

                case Object obj:
                    return obj == null ? string.Empty : GlobalObjectId.GetGlobalObjectIdSlow(obj).ToString();

                default:
                    Debug.LogWarning($"Cannot save inspector function argument of type {type.Name}");
                    return string.Empty;
            }
        }

        private static bool TryDeserialize(Type type, string text, out object value)
        {
            value = null;

            if (type == typeof(int))
            {
                bool ok = int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i);
                value = i;
                return ok;
            }

            if (type == typeof(float))
            {
                bool ok = TryParseFloat(text, out float f);
                value = f;
                return ok;
            }

            if (type == typeof(bool))
            {
                bool ok = bool.TryParse(text, out bool b);
                value = b;
                return ok;
            }

            if (type == typeof(Vector2))
            {
                string[] parts = text.Split(';');
                if (parts.Length != 2 || !TryParseFloat(parts[0], out float x) || !TryParseFloat(parts[1], out float y))
                    return false;

                value = new Vector2(x, y);
                return true;
            }

            if (type == typeof(Vector3))
            {
                string[] parts = text.Split(';');
                if (parts.Length != 3
                    || !TryParseFloat(parts[0], out float x)
                    || !TryParseFloat(parts[1], out float y)
                    || !TryParseFloat(parts[2], out float z))
                    return false;

                value = new Vector3(x, y, z);
                return true;
            }

            // Saved by name so reordering enum members does not change the selected value
            if (type.IsEnum)
            {
                if (!Enum.TryParse(type, text, false, out object e))
                    return false;

                value = e;
                return true;
            }

            if (typeof(Object).IsAssignableFrom(type))
            {
                if (string.IsNullOrEmpty(text))
                    return true;

                if (!GlobalObjectId.TryParse(text, out GlobalObjectId id))
                    return false;

                // Comes back null if the object was deleted or its scene is not loaded
                Object obj = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id);
                if (obj == null || !type.IsInstanceOfType(obj))
                    return false;

                value = obj;
                return true;
            }

            return false;
        }

        private static string Format(float f) => f.ToString("R", CultureInfo.InvariantCulture);

        private static bool TryParseFloat(string text, out float f)
            => float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out f);
    }
}
