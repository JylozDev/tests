namespace Models.Models.BuildingLootInitialize;

public class BuildingLootInitializeModel
{
	private readonly BuildingLootModel _buildingLootModel; //Field offset: 0x10
	private readonly PlotSlotDescription _plotSlotDescription; //Field offset: 0x18

	public BuildingLootInitializeModel(BuildingLootModel buildingLootModel, PlotSlotDescription plotSlotDescription) { }

	public void Initialize(WorldEntitiesModel worldEntitiesModel) { }

}

