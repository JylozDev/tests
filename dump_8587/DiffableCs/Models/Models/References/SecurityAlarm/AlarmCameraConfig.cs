namespace Models.References.SecurityAlarm;

[BinarySerializable]
public class AlarmCameraConfig
{
	[CompilerGenerated]
	private readonly int <MaxProgress>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <TickProgressHeatAmount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <TickProgressChillAmount>k__BackingField; //Field offset: 0x18

	public int MaxProgress
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int TickProgressChillAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int TickProgressHeatAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public AlarmCameraConfig(int maxProgress, int tickProgressHeatAmount, int tickProgressChillAmount) { }

	[CompilerGenerated]
	public int get_MaxProgress() { }

	[CompilerGenerated]
	public int get_TickProgressChillAmount() { }

	[CompilerGenerated]
	public int get_TickProgressHeatAmount() { }

}

