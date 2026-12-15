namespace Models.Models.BuildingGroupLoot;

public class BuildingGroupLootModel
{
	private const int _limit = 1; //Field offset: 0x0
	private int _groupLootSpawnedAmount; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocationBuildingGroupLootDescription <Description>k__BackingField; //Field offset: 0x18

	public LocationBuildingGroupLootDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int GroupLootSpawnedAmount
	{
		 get { } //Length: 95
		 set { } //Length: 150
	}

	public bool IsGroupLootLimitReached
	{
		 get { } //Length: 8
	}

	public BuildingGroupLootModel(LocationBuildingGroupLootDescription description) { }

	[CompilerGenerated]
	public LocationBuildingGroupLootDescription get_Description() { }

	public int get_GroupLootSpawnedAmount() { }

	public bool get_IsGroupLootLimitReached() { }

	public void Reset() { }

	public void set_GroupLootSpawnedAmount(int value) { }

}

