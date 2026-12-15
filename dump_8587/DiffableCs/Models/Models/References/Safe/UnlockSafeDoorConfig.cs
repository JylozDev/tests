namespace Models.References.Safe;

[BinarySerializable]
public class UnlockSafeDoorConfig
{
	[CompilerGenerated]
	private readonly int <RequiredPlayersCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <SetDrillTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <RemoveDrillTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <RemoveDrillCoinsReward>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <DrillItemFunc>k__BackingField; //Field offset: 0x30

	public InventoryItemDescription DrillItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> DrillItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int RemoveDrillCoinsReward
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long RemoveDrillTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int RequiredPlayersCount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public long SetDrillTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UnlockSafeDoorConfig(int requiredPlayersCount, long setDrillTime, long removeDrillTime, int removeDrillCoinsReward, Func<InventoryItemDescription> drillItemFunc) { }

	public InventoryItemDescription get_DrillItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_DrillItemFunc() { }

	[CompilerGenerated]
	public int get_RemoveDrillCoinsReward() { }

	[CompilerGenerated]
	public long get_RemoveDrillTime() { }

	[CompilerGenerated]
	public int get_RequiredPlayersCount() { }

	[CompilerGenerated]
	public long get_SetDrillTime() { }

}

