namespace Models.References.SecurityPanel;

[BinarySerializable]
public class SecurityPanelDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly long <RepairTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <HackTime>k__BackingField; //Field offset: 0x28

	public long HackTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long RepairTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SecurityPanelDescription(string id, int index, long repairTime, long hackTime) { }

	[CompilerGenerated]
	public long get_HackTime() { }

	[CompilerGenerated]
	public long get_RepairTime() { }

}

