namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::Property (128))]
public class UMPropertyEditorAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <EditorTypeName>k__BackingField; //Field offset: 0x10

	public Type EditorType
	{
		 get { } //Length: 101
	}

	public string EditorTypeName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UMPropertyEditorAttribute(string editorTypeName) { }

	public UMPropertyEditorAttribute(Type editorType) { }

	public Type get_EditorType() { }

	[CompilerGenerated]
	public string get_EditorTypeName() { }

}

