namespace Models.References.Building;

[BinarySerializable]
public class SecurityAlarmConfig
{
	[CompilerGenerated]
	private readonly long <TriggerDuration>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <AlarmDuration>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <PanelRepairCoinsReward>k__BackingField; //Field offset: 0x20

	public long AlarmDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int PanelRepairCoinsReward
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long TriggerDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SecurityAlarmConfig(long triggerDuration, long alarmDuration, int panelRepairCoinsReward) { }

	[CompilerGenerated]
	public long get_AlarmDuration() { }

	[CompilerGenerated]
	public int get_PanelRepairCoinsReward() { }

	[CompilerGenerated]
	public long get_TriggerDuration() { }

}

