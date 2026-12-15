namespace Models.Models.DamageZoneInitialize;

public class DamageZoneInitializeModel
{
	private readonly DamageZoneModel _model; //Field offset: 0x10
	private readonly DescriptionModel<DamageZoneDescription> _descriptionModel; //Field offset: 0x18

	public DamageZoneInitializeModel(DamageZoneModel model, DescriptionModel<DamageZoneDescription> descriptionModel) { }

	public void InitializeKinematic(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, DamageZoneDescription description, in Vector3 parentPosition, in Quaternion parentOrientation) { }

	private void InitializePhysicsBodies(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, CollidersIdData collidersIdData) { }

	public void InitializeStatic(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, DamageZoneDescription description, in Vector3 parentPosition, in Quaternion parentOrientation) { }

}

