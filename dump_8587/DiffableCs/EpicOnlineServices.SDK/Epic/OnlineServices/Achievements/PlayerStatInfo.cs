namespace Epic.OnlineServices.Achievements;

public struct PlayerStatInfo
{
	[CompilerGenerated]
	private Utf8String <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <CurrentValue>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private int <ThresholdValue>k__BackingField; //Field offset: 0xC

	public int CurrentValue
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String Name
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int ThresholdValue
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public int get_CurrentValue() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Name() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_ThresholdValue() { }

	[CompilerGenerated]
	public void set_CurrentValue(int value) { }

	[CompilerGenerated]
	public void set_Name(Utf8String value) { }

	[CompilerGenerated]
	public void set_ThresholdValue(int value) { }

}

