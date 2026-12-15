namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MethodImport
{
	private readonly MethodImportAttributes _attributes; //Field offset: 0x0
	private readonly StringHandle _name; //Field offset: 0x4
	private readonly ModuleReferenceHandle _module; //Field offset: 0x8

	public MethodImportAttributes Attributes
	{
		 get { } //Length: 4
	}

	public ModuleReferenceHandle Module
	{
		 get { } //Length: 4
	}

	public StringHandle Name
	{
		 get { } //Length: 4
	}

	internal MethodImport(MethodImportAttributes attributes, StringHandle name, ModuleReferenceHandle module) { }

	public MethodImportAttributes get_Attributes() { }

	public ModuleReferenceHandle get_Module() { }

	public StringHandle get_Name() { }

}

