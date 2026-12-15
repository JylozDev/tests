namespace Models.Models.CompoundWallModel;

public interface ICompoundWallModel
{

	public IPrimitiveModel<Boolean> BlockingColliderFlagModel
	{
		 get { } //Length: 0
	}

	public List<PhysicsBodyId> BlockingCollidersBodies
	{
		 get { } //Length: 0
	}

	public PlotBuildingKinematicEntitiesModel BuildingKinematicEntitiesModel
	{
		 get { } //Length: 0
	}

	public CollidersIdData CollidersIdData
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<DamageZoneModel> DamageZones
	{
		 get { } //Length: 0
	}

	public DefenseBlockPublicModel DefenseBlockPublicModel
	{
		 get { } //Length: 0
	}

	public DescriptionModel<LocationCompoundWallDescription> DescriptionModel
	{
		 get { } //Length: 0
	}

	public DestroyCompoundWallModel DestroyModel
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<CompoundWallDoorSlotDescription, BuilderDoorModel> Doors
	{
		 get { } //Length: 0
	}

	public InitializeCompoundWallModel InitializeModel
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<Boolean> get_BlockingColliderFlagModel() { }

	public List<PhysicsBodyId> get_BlockingCollidersBodies() { }

	public PlotBuildingKinematicEntitiesModel get_BuildingKinematicEntitiesModel() { }

	public CollidersIdData get_CollidersIdData() { }

	public IReadOnlyList<DamageZoneModel> get_DamageZones() { }

	public DefenseBlockPublicModel get_DefenseBlockPublicModel() { }

	public DescriptionModel<LocationCompoundWallDescription> get_DescriptionModel() { }

	public DestroyCompoundWallModel get_DestroyModel() { }

	public IReadOnlyDictionary<CompoundWallDoorSlotDescription, BuilderDoorModel> get_Doors() { }

	public InitializeCompoundWallModel get_InitializeModel() { }

}

