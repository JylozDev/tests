namespace Models.Models.FirstAidCabinetDestroy;

public class FirstAidCabinetDestroyModel
{
	private readonly FirstAidCabinetModel _model; //Field offset: 0x10
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds; //Field offset: 0x18
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x20

	public FirstAidCabinetDestroyModel(FirstAidCabinetModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData) { }

	public void Destroy(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel) { }

	private void DestroyPhysics(PhysicsSceneModel physicsSceneModel) { }

}

