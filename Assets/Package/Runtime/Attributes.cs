using System;
using UnityEngine;

namespace Pacore
{
    [AttributeUsage(AttributeTargets.Field)]
    public class InspectorReadOnlyAttribute : PropertyAttribute { }
    
    [AttributeUsage(AttributeTargets.Field)]
    public class AlwaysExpandedInspectorAttribute : PropertyAttribute { }

    public interface IAlwaysExpandInspector { }

    [AttributeUsage(AttributeTargets.Method)]
    public class InspectorCallableAttribute : PropertyAttribute
    {
        public string InspectorMethodName { get; }

        public InspectorCallableAttribute(string inspectorMethodName)
        {
            InspectorMethodName = inspectorMethodName;
        }
    }
}
