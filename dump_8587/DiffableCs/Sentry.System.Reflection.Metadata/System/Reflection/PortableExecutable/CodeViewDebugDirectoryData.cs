namespace System.Reflection.PortableExecutable;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct CodeViewDebugDirectoryData
{
	[CompilerGenerated]
	private readonly Guid <Guid>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <Age>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Path>k__BackingField; //Field offset: 0x18

	public int Age
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public Guid Guid
	{
		[CompilerGenerated]
		 get { } //Length: 10
	}

	public string Path
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal CodeViewDebugDirectoryData(Guid guid, int age, string path) { }

	[CompilerGenerated]
	public int get_Age() { }

	[CompilerGenerated]
	public Guid get_Guid() { }

	[CompilerGenerated]
	public string get_Path() { }

}

