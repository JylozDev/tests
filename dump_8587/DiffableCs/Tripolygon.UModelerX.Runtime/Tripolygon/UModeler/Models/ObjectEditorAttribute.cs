namespace Tripolygon.UModeler.Models;

[AttributeUsage(384)]
public class ObjectEditorAttribute : UMPropertyEditorAttribute
{
	[CompilerGenerated]
	private bool <AllowSceneObjects>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <ObjectTypeName>k__BackingField; //Field offset: 0x20

	public bool AllowSceneObjects
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Type ObjectType
	{
		 get { } //Length: 101
		 set { } //Length: 136
	}

	public string ObjectTypeName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ObjectEditorAttribute() { }

	[CompilerGenerated]
	public bool get_AllowSceneObjects() { }

	public Type get_ObjectType() { }

	[CompilerGenerated]
	public string get_ObjectTypeName() { }

	[CompilerGenerated]
	public void set_AllowSceneObjects(bool value) { }

	public void set_ObjectType(Type value) { }

	[CompilerGenerated]
	public void set_ObjectTypeName(string value) { }

}

