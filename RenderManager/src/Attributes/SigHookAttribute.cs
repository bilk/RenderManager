namespace RenderManager.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public class SigConditionHookAttribute(string Signature, string Condition) : Attribute
{
    public string Signature { get; } = Signature;
    public string Condition { get; } = Condition;
}
