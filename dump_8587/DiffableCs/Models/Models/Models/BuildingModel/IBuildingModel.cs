namespace Models.Models.BuildingModel;

public interface IBuildingModel
{

	public IEnumerable<AccessEntityModel> AccessEntities
	{
		 get { } //Length: 0
	}

	public CamerasModel CamerasModel
	{
		 get { } //Length: 0
	}

	public CopEquipBoxesModel CopEquipBoxes
	{
		 get { } //Length: 0
	}

	public CumulativeChargersModel CumulativeChargersModel
	{
		 get { } //Length: 0
	}

	public LocationBuildingDescription Description
	{
		 get { } //Length: 0
	}

	public BuildingDestroyModel DestroyModel
	{
		 get { } //Length: 0
	}

	public BuildingGroupLootsModel GroupLootsModel
	{
		 get { } //Length: 0
	}

	public int Id
	{
		 get { } //Length: 0
	}

	public BuildingInitializeModel InitializeModel
	{
		 get { } //Length: 0
	}

	public LootNodesModel LootNodesModel
	{
		 get { } //Length: 0
	}

	public BuildingRandomCargosModel RandomCargosModel
	{
		 get { } //Length: 0
	}

	public IEnumerable<RandomLootObjectModel> RandomLootObjects
	{
		 get { } //Length: 0
	}

	public BuildingResetTimeModel ResetTime
	{
		 get { } //Length: 0
	}

	public SafeClosePanelModel SafeClosePanelModel
	{
		 get { } //Length: 0
	}

	public SafeDoorModel SafeDoorModel
	{
		 get { } //Length: 0
	}

	public SecurityAlarmModel SecurityAlarmModel
	{
		 get { } //Length: 0
	}

	public SecurityPanelModel SecurityPanelModel
	{
		 get { } //Length: 0
	}

	public BuildingStaticCargosModel StaticCargosModel
	{
		 get { } //Length: 0
	}

	public IEnumerable<StaticLootObjectModel> StaticLootObjects
	{
		 get { } //Length: 0
	}

	public VigilantNpcsModel VigilantNpcsModel
	{
		 get { } //Length: 0
	}

	public IEnumerable<AccessEntityModel> get_AccessEntities() { }

	public CamerasModel get_CamerasModel() { }

	public CopEquipBoxesModel get_CopEquipBoxes() { }

	public CumulativeChargersModel get_CumulativeChargersModel() { }

	public LocationBuildingDescription get_Description() { }

	public BuildingDestroyModel get_DestroyModel() { }

	public BuildingGroupLootsModel get_GroupLootsModel() { }

	public int get_Id() { }

	public BuildingInitializeModel get_InitializeModel() { }

	public LootNodesModel get_LootNodesModel() { }

	public BuildingRandomCargosModel get_RandomCargosModel() { }

	public IEnumerable<RandomLootObjectModel> get_RandomLootObjects() { }

	public BuildingResetTimeModel get_ResetTime() { }

	public SafeClosePanelModel get_SafeClosePanelModel() { }

	public SafeDoorModel get_SafeDoorModel() { }

	public SecurityAlarmModel get_SecurityAlarmModel() { }

	public SecurityPanelModel get_SecurityPanelModel() { }

	public BuildingStaticCargosModel get_StaticCargosModel() { }

	public IEnumerable<StaticLootObjectModel> get_StaticLootObjects() { }

	public VigilantNpcsModel get_VigilantNpcsModel() { }

}

