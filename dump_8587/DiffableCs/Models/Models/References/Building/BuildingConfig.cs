namespace Models.References.Building;

[BinarySerializable]
public class BuildingConfig
{
	[CompilerGenerated]
	private readonly long <ProlongResetTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxResetEmptyAttemptsCount>k__BackingField; //Field offset: 0x18

	public int MaxResetEmptyAttemptsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long ProlongResetTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuildingConfig(long prolongResetTime, int maxResetEmptyAttemptsCount) { }

	[CompilerGenerated]
	public int get_MaxResetEmptyAttemptsCount() { }

	[CompilerGenerated]
	public long get_ProlongResetTime() { }

}

