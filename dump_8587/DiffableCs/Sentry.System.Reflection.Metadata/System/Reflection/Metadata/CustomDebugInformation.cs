namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct CustomDebugInformation
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	private CustomDebugInformationHandle Handle
	{
		private get { } //Length: 4
	}

	public GuidHandle Kind
	{
		 get { } //Length: 42
	}

	public EntityHandle Parent
	{
		 get { } //Length: 42
	}

	public BlobHandle Value
	{
		 get { } //Length: 42
	}

	[NullableContext(1)]
	internal CustomDebugInformation(MetadataReader reader, CustomDebugInformationHandle handle) { }

	private CustomDebugInformationHandle get_Handle() { }

	public GuidHandle get_Kind() { }

	public EntityHandle get_Parent() { }

	public BlobHandle get_Value() { }

}

