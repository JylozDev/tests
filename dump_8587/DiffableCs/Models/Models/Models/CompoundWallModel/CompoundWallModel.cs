namespace Models.Models.CompoundWallModel;

public class CompoundWallModel : ICompoundWallModel
{
	[CompilerGenerated]
	private readonly DescriptionModel<LocationCompoundWallDescription> <DescriptionModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InitializeCompoundWallModel <InitializeModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly DestroyCompoundWallModel <DestroyModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CompoundWallDoorSlotDescription, BuilderDoorModel> <Doors>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IReadOnlyList<DamageZoneModel> <DamageZones>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly List<PhysicsBodyId> <BlockingCollidersBodies>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly CollidersIdData <CollidersIdData>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly PlotBuildingKinematicEntitiesModel <BuildingKinematicEntitiesModel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <BlockingColliderFlagModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly DefenseBlockPublicModel <DefenseBlockPublicModel>k__BackingField; //Field offset: 0x58

	public override IPrimitiveModel<Boolean> BlockingColliderFlagModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override List<PhysicsBodyId> BlockingCollidersBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override PlotBuildingKinematicEntitiesModel BuildingKinematicEntitiesModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CollidersIdData CollidersIdData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IReadOnlyList<DamageZoneModel> DamageZones
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override DefenseBlockPublicModel DefenseBlockPublicModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override DescriptionModel<LocationCompoundWallDescription> DescriptionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override DestroyCompoundWallModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IReadOnlyDictionary<CompoundWallDoorSlotDescription, BuilderDoorModel> Doors
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InitializeCompoundWallModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CompoundWallModel(CompoundWallData data, PlotModel plotModel) { }

	[CompilerGenerated]
	public override IPrimitiveModel<Boolean> get_BlockingColliderFlagModel() { }

	[CompilerGenerated]
	public override List<PhysicsBodyId> get_BlockingCollidersBodies() { }

	[CompilerGenerated]
	public override PlotBuildingKinematicEntitiesModel get_BuildingKinematicEntitiesModel() { }

	[CompilerGenerated]
	public override CollidersIdData get_CollidersIdData() { }

	[CompilerGenerated]
	public override IReadOnlyList<DamageZoneModel> get_DamageZones() { }

	[CompilerGenerated]
	public override DefenseBlockPublicModel get_DefenseBlockPublicModel() { }

	[CompilerGenerated]
	public override DescriptionModel<LocationCompoundWallDescription> get_DescriptionModel() { }

	[CompilerGenerated]
	public override DestroyCompoundWallModel get_DestroyModel() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<CompoundWallDoorSlotDescription, BuilderDoorModel> get_Doors() { }

	[CompilerGenerated]
	public override InitializeCompoundWallModel get_InitializeModel() { }

}

