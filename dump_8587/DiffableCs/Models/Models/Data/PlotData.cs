namespace Models.Data;

public class PlotData : CompositeData
{
	[CompilerGenerated]
	private readonly PlotSlotDescription <PlotSlotDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <OwnerPublicId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ClanBonusData <ClanBonus>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <VipEndTs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<MainBuildingDescription> <MainBuildingSlot>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<CompoundWallDescription> <CompoundWallSlot>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData`1<OutbuildingDescription>> <OutbuildingSlots>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly MainBuildingData <MainBuilding>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ReferenceMapData<OutbuildingSlotDescription, OutbuildingData> <Outbuildings>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly CompoundWallData <CompoundWall>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly BuildingLootData <MainBuildingLoot>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ReferenceMapData<OutbuildingSlotDescription, BuildingLootData> <OutbuildingLoots>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly BuildingLootData <CompoundWallLoot>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ChangeBuildingExpiringResourceTs>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ChangeBuildingExpiringResourceAmount>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ChangeFurnitureExpiringResourceTs>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ChangeFurnitureExpiringResourceAmount>k__BackingField; //Field offset: 0xA0

	public IPrimitiveData<Int32> ChangeBuildingExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ChangeBuildingExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ChangeFurnitureExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ChangeFurnitureExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanBonusData ClanBonus
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CompoundWallData CompoundWall
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuildingLootData CompoundWallLoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<CompoundWallDescription> CompoundWallSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MainBuildingData MainBuilding
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuildingLootData MainBuildingLoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<MainBuildingDescription> MainBuildingSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<OutbuildingSlotDescription, BuildingLootData> OutbuildingLoots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<OutbuildingSlotDescription, OutbuildingData> Outbuildings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData`1<OutbuildingDescription>> OutbuildingSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> OwnerPublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotSlotDescription PlotSlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> VipEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotData(PlotSlotDescription plotSlotDescription, IPrimitiveData<Int64> ownerPublicId, ClanBonusData clanBonus, IPrimitiveData<Int64> vipEndTs, IPrimitiveData<MainBuildingDescription> mainBuildingSlot, IPrimitiveData<CompoundWallDescription> compoundWallSlot, ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData`1<OutbuildingDescription>> outbuildingSlots, MainBuildingData mainBuilding, ReferenceMapData<OutbuildingSlotDescription, OutbuildingData> outbuildings, CompoundWallData compoundWall, BuildingLootData mainBuildingLoot, ReferenceMapData<OutbuildingSlotDescription, BuildingLootData> outbuildingLoots, BuildingLootData compoundWallLoot) { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ChangeBuildingExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ChangeBuildingExpiringResourceTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ChangeFurnitureExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ChangeFurnitureExpiringResourceTs() { }

	[CompilerGenerated]
	public ClanBonusData get_ClanBonus() { }

	[CompilerGenerated]
	public CompoundWallData get_CompoundWall() { }

	[CompilerGenerated]
	public BuildingLootData get_CompoundWallLoot() { }

	[CompilerGenerated]
	public IPrimitiveData<CompoundWallDescription> get_CompoundWallSlot() { }

	[CompilerGenerated]
	public MainBuildingData get_MainBuilding() { }

	[CompilerGenerated]
	public BuildingLootData get_MainBuildingLoot() { }

	[CompilerGenerated]
	public IPrimitiveData<MainBuildingDescription> get_MainBuildingSlot() { }

	[CompilerGenerated]
	public ReferenceMapData<OutbuildingSlotDescription, BuildingLootData> get_OutbuildingLoots() { }

	[CompilerGenerated]
	public ReferenceMapData<OutbuildingSlotDescription, OutbuildingData> get_Outbuildings() { }

	[CompilerGenerated]
	public ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData`1<OutbuildingDescription>> get_OutbuildingSlots() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_OwnerPublicId() { }

	[CompilerGenerated]
	public PlotSlotDescription get_PlotSlotDescription() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_VipEndTs() { }

}

