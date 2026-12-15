namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/Constraints/Constraint.bindings.h")]
[NativeType(CodegenOptions = CodegenOptions::Custom (1), Header = "Modules/Animation/Constraints/ConstraintSource.h", IntermediateScriptingStructName = "MonoConstraintSource")]
[UsedByNativeCode]
public struct ConstraintSource
{
	[NativeName("sourceTransform")]
	private Transform m_SourceTransform; //Field offset: 0x0
	[NativeName("weight")]
	private float m_Weight; //Field offset: 0x8

}

