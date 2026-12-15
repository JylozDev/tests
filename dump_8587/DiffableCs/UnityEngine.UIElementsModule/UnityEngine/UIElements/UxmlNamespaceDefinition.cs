namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct UxmlNamespaceDefinition : IEquatable<UxmlNamespaceDefinition>
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static readonly UxmlNamespaceDefinition <Empty>k__BackingField; //Field offset: 0x0
	public string prefix; //Field offset: 0x0
	public string resolvedNamespace; //Field offset: 0x8

	public static UxmlNamespaceDefinition Empty
	{
		[CompilerGenerated]
		 get { } //Length: 90
	}

	private static UxmlNamespaceDefinition() { }

	public override bool Equals(UxmlNamespaceDefinition other) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public static UxmlNamespaceDefinition get_Empty() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(UxmlNamespaceDefinition lhs, UxmlNamespaceDefinition rhs) { }

}

