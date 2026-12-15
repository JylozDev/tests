namespace Models.Models.BuildingModel;

public class BuildingModel : IBuildingModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CollidersIdData <.cctor>b__67_0() { }

	}

	private static readonly Pool<CollidersIdData> _collidersIdDataPool; //Field offset: 0x0
	private readonly List<PhysicsBodyId> _cameraBodies; //Field offset: 0x10
	private readonly List<PhysicsBodyId> _vigilantNpcsBodies; //Field offset: 0x18
	private readonly List<PhysicsBodyId> _triggerZoneBodies; //Field offset: 0x20
	private readonly List<CollidersIdData> _staticLootCollidersIdData; //Field offset: 0x28
	private readonly List<CollidersIdData> _randomLootCollidersIdData; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly LocationBuildingDescription <Description>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly BuildingResetTimeModel <ResetTime>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly CopEquipBoxesModel <CopEquipBoxes>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IEnumerable<StaticLootObjectModel> <StaticLootObjects>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IEnumerable<RandomLootObjectModel> <RandomLootObjects>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IEnumerable<AccessEntityModel> <AccessEntities>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly CamerasModel <CamerasModel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly BuildingInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly BuildingDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly VigilantNpcsModel <VigilantNpcsModel>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly LootNodesModel <LootNodesModel>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly SecurityPanelModel <SecurityPanelModel>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly BuildingGroupLootsModel <GroupLootsModel>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly BuildingStaticCargosModel <StaticCargosModel>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly BuildingRandomCargosModel <RandomCargosModel>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly SafeDoorModel <SafeDoorModel>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly SafeClosePanelModel <SafeClosePanelModel>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly SecurityAlarmModel <SecurityAlarmModel>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly CumulativeChargersModel <CumulativeChargersModel>k__BackingField; //Field offset: 0xD0

	public override IEnumerable<AccessEntityModel> AccessEntities
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CamerasModel CamerasModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CopEquipBoxesModel CopEquipBoxes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CumulativeChargersModel CumulativeChargersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override LocationBuildingDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BuildingDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BuildingGroupLootsModel GroupLootsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int Id
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public override BuildingInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override LootNodesModel LootNodesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BuildingRandomCargosModel RandomCargosModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IEnumerable<RandomLootObjectModel> RandomLootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BuildingResetTimeModel ResetTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override SafeClosePanelModel SafeClosePanelModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override SafeDoorModel SafeDoorModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override SecurityAlarmModel SecurityAlarmModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override SecurityPanelModel SecurityPanelModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BuildingStaticCargosModel StaticCargosModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IEnumerable<StaticLootObjectModel> StaticLootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override VigilantNpcsModel VigilantNpcsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static BuildingModel() { }

	public BuildingModel(int id, BuildingData data) { }

	[CompilerGenerated]
	public override IEnumerable<AccessEntityModel> get_AccessEntities() { }

	[CompilerGenerated]
	public override CamerasModel get_CamerasModel() { }

	[CompilerGenerated]
	public override CopEquipBoxesModel get_CopEquipBoxes() { }

	[CompilerGenerated]
	public override CumulativeChargersModel get_CumulativeChargersModel() { }

	[CompilerGenerated]
	public override LocationBuildingDescription get_Description() { }

	[CompilerGenerated]
	public override BuildingDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public override BuildingGroupLootsModel get_GroupLootsModel() { }

	[CompilerGenerated]
	public override int get_Id() { }

	[CompilerGenerated]
	public override BuildingInitializeModel get_InitializeModel() { }

	[CompilerGenerated]
	public override LootNodesModel get_LootNodesModel() { }

	[CompilerGenerated]
	public override BuildingRandomCargosModel get_RandomCargosModel() { }

	[CompilerGenerated]
	public override IEnumerable<RandomLootObjectModel> get_RandomLootObjects() { }

	[CompilerGenerated]
	public override BuildingResetTimeModel get_ResetTime() { }

	[CompilerGenerated]
	public override SafeClosePanelModel get_SafeClosePanelModel() { }

	[CompilerGenerated]
	public override SafeDoorModel get_SafeDoorModel() { }

	[CompilerGenerated]
	public override SecurityAlarmModel get_SecurityAlarmModel() { }

	[CompilerGenerated]
	public override SecurityPanelModel get_SecurityPanelModel() { }

	[CompilerGenerated]
	public override BuildingStaticCargosModel get_StaticCargosModel() { }

	[CompilerGenerated]
	public override IEnumerable<StaticLootObjectModel> get_StaticLootObjects() { }

	[CompilerGenerated]
	public override VigilantNpcsModel get_VigilantNpcsModel() { }

}

