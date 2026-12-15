namespace Models.Models.DefenseBlockPublicInitialize;

public class DefenseBlockPublicInitializeModel
{
	private readonly DefenseBlockPublicModel _model; //Field offset: 0x10

	public DefenseBlockPublicInitializeModel(DefenseBlockPublicModel model) { }

	private void InitializeCommon(WorldEntitiesModel worldEntitiesModel, LocationDefenseBlockDescription description, IReadOnlyCollection<Int32> connectedEntityIds) { }

	public void InitializeLocation(WorldEntitiesModel worldEntitiesModel, LocationDefenseBlockDescription description, IReadOnlyCollection<Int32> connectedEntityIds) { }

	public void InitializePlot(WorldEntitiesModel worldEntitiesModel, LocationDefenseBlockDescription description) { }

}

