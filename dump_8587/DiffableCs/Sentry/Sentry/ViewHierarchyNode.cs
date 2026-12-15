namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public abstract class ViewHierarchyNode : ISentryJsonSerializable
{
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<ViewHierarchyNode> _children; //Field offset: 0x10
	[CompilerGenerated]
	private string <Type>k__BackingField; //Field offset: 0x18

	public List<ViewHierarchyNode> Children
	{
		 get { } //Length: 123
		 set { } //Length: 13
	}

	public string Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected ViewHierarchyNode(string type) { }

	public List<ViewHierarchyNode> get_Children() { }

	[CompilerGenerated]
	public string get_Type() { }

	public void set_Children(List<ViewHierarchyNode> value) { }

	[CompilerGenerated]
	public void set_Type(string value) { }

	protected abstract void WriteAdditionalProperties(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

