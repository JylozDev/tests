namespace Models.Models.BuildingLoot;

public class BuildingLootModel
{
	[CompilerGenerated]
	private readonly LocationBuildingLootDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPositionModel <PositionModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly BuildingLootInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BuildingLootDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <RemoveTsModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasCargo>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <LootChanged>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveModel<BuilderBuildingTypeDescription> <SourceBuildingType>k__BackingField; //Field offset: 0x48

	public LocationBuildingLootDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuildingLootDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> HasCargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		 get { } //Length: 35
	}

	public BuildingLootInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsActive
	{
		 get { } //Length: 127
	}

	public bool LootChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IPositionModel PositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int64> RemoveTsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<BuilderBuildingTypeDescription> SourceBuildingType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuildingLootModel(LocationBuildingLootDescription description, BuildingLootData data, PlotSlotDescription plotDescription) { }

	[CompilerGenerated]
	public LocationBuildingLootDescription get_Description() { }

	[CompilerGenerated]
	public BuildingLootDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HasCargo() { }

	public int get_Id() { }

	[CompilerGenerated]
	public BuildingLootInitializeModel get_InitializeModel() { }

	public bool get_IsActive() { }

	[CompilerGenerated]
	public bool get_LootChanged() { }

	[CompilerGenerated]
	public IPositionModel get_PositionModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_RemoveTsModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<BuilderBuildingTypeDescription> get_SourceBuildingType() { }

	public void Set(long removeTs) { }

	[CompilerGenerated]
	public void set_LootChanged(bool value) { }

	public void Unset() { }

}

