using Pacore;
using UnityEngine;

public class TestComponent : MonoBehaviour
{
    public MonoBehaviourScript Script;

    public NumericRange Range;

    public SmoothedValue SmoothedFloat;
    public SmoothedVector2 SmoothedVector2;
    public SmoothedVector3 SmoothedVector3;
    
    [InspectorReadOnly]
    public int IntegerValue;

    [InspectorCallable("Test Function")]
    public void TestFunction()
    {
        Debug.Log($"Current value is {IntegerValue}");
    }
}
