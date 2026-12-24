using Pacore;
using UnityEngine;

public class Foo { }

public class TestComponent : MonoBehaviour
{
    public MonoBehaviourScript Script;

    public NumericRange Range;

    public SmoothedValue SmoothedFloat;
    public SmoothedVector2 SmoothedVector2;
    public SmoothedVector3 SmoothedVector3;
    
    public int IntegerValue;

    [InspectorCallable("Test Function")]
    public void TestFunction()
    {
        Debug.Log($"Current value is {IntegerValue}");
    }

    [InspectorCallable("Test Function With Param")]
    public void TestFunctionWithParam(float value)
    {
        Debug.Log($"Parameter value is {value}");
    }

    [InspectorCallable("Foo function")]
    public void TakeFoo(Foo f) { }

    [InspectorCallable("Test Function With All Params")]
    public void TestFunctionWithAllParams(int count, bool flag, Vector2 v2, Vector3 v3, Space space, Transform target, float scale = 1.5f)
    {
        Debug.Log($"count={count}, flag={flag}, v2={v2}, v3={v3}, space={space}, target={(target ? target.name : "null")}, scale={scale}");
    }
}
