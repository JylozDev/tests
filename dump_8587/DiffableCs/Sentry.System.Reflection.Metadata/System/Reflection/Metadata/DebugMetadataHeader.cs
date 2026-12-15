namespace System.Reflection.Metadata;

internal sealed class DebugMetadataHeader
{
	[CompilerGenerated]
	private readonly ImmutableArray<Byte> <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly MethodDefinitionHandle <EntryPoint>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <IdStartOffset>k__BackingField; //Field offset: 0x1C

	public MethodDefinitionHandle EntryPoint
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ImmutableArray<Byte> Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int IdStartOffset
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	internal DebugMetadataHeader(ImmutableArray<Byte> id, MethodDefinitionHandle entryPoint, int idStartOffset) { }

	[CompilerGenerated]
	public MethodDefinitionHandle get_EntryPoint() { }

	[CompilerGenerated]
	public ImmutableArray<Byte> get_Id() { }

	[CompilerGenerated]
	public int get_IdStartOffset() { }

}

