namespace Epic.OnlineServices.ProgressionSnapshot;

public struct AddProgressionOptions
{
	[CompilerGenerated]
	private uint <SnapshotId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <Key>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <Value>k__BackingField; //Field offset: 0x10

	public Utf8String Key
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint SnapshotId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public Utf8String Value
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Key() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_SnapshotId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Value() { }

	[CompilerGenerated]
	public void set_Key(Utf8String value) { }

	[CompilerGenerated]
	public void set_SnapshotId(uint value) { }

	[CompilerGenerated]
	public void set_Value(Utf8String value) { }

}

