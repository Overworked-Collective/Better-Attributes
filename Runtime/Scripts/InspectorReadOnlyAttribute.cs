using UnityEngine;

[System.AttributeUsage(System.AttributeTargets.Field)]
public class InspectorReadOnlyAttribute : PropertyAttribute
{
    public InspectorReadOnlyAttribute()
    {
        order = -10;
    }
}
