namespace RenderManager.InteropGenerator;

public record HookInfo
(
    ClassInfo ClassInfo,
    MethodInfo MethodInfo,
    string Signature,
    string Condition
);

public record ClassInfo
(
    string FullyQualifiedMedataName,
    string Namespace,
    string[] Hierarchy
)
{
    public string Name => Hierarchy[0];
}

public record MethodInfo
(
    string Name,
    string Modifiers,
    string ReturnType,
    bool IsStatic,
    ParameterInfo[] Parameters
);


public record ParameterInfo
(
    string Name,
    string Type
);
