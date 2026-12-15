namespace Epic.OnlineServices.Stats;

public struct IngestData
{
	[CompilerGenerated]
	private Utf8String <StatName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <IngestAmount>k__BackingField; //Field offset: 0x8

	public int IngestAmount
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String StatName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public int get_IngestAmount() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_StatName() { }

	[CompilerGenerated]
	public void set_IngestAmount(int value) { }

	[CompilerGenerated]
	public void set_StatName(Utf8String value) { }

}

