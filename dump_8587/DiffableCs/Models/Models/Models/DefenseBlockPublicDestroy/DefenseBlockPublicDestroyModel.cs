namespace Models.Models.DefenseBlockPublicDestroy;

public class DefenseBlockPublicDestroyModel
{
	private readonly DefenseBlockPublicModel _model; //Field offset: 0x10

	public DefenseBlockPublicDestroyModel(DefenseBlockPublicModel model) { }

	private void DestroyCommon(WorldEntitiesModel worldEntitiesModel, IReadOnlyCollection<Int32> connectedEntityIds) { }

	public void DestroyLocation(WorldEntitiesModel worldEntitiesModel, IReadOnlyCollection<Int32> connectedEntityIds) { }

	public void DestroyPlot(WorldEntitiesModel worldEntitiesModel) { }

}

