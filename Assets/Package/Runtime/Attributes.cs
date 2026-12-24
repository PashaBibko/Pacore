using System;
using JetBrains.Annotations;
using UnityEngine;

namespace Pacore
{
    [AttributeUsage(AttributeTargets.Field)]
    public class InspectorReadOnlyAttribute : PropertyAttribute { }
    
    [AttributeUsage(AttributeTargets.Field)]
    public class AlwaysExpandedInspectorAttribute : PropertyAttribute { }

    public interface IAlwaysExpandInspector { }
    
    [AttributeUsage(AttributeTargets.Field)]
    public class RequiredFieldAttribute : PropertyAttribute { }

    [MeansImplicitUse, AttributeUsage(AttributeTargets.Method)]
    public class InspectorCallableAttribute : PropertyAttribute
    {
        public string InspectorMethodName { get; }
        
        public bool LogResult { get; }

        public InspectorCallableAttribute(string inspectorMethodName, bool logResult = false)
        {
            InspectorMethodName = inspectorMethodName;
            LogResult = logResult;
        }
    }
}
