namespace Models.Models.DamageZoneDestroy;

public class DamageZoneDestroyModel
{
	private readonly DamageZoneModel _model; //Field offset: 0x10
	private readonly DescriptionModel<DamageZoneDescription> _descriptionModel; //Field offset: 0x18

	public DamageZoneDestroyModel(DamageZoneModel model, DescriptionModel<DamageZoneDescription> descriptionModel) { }

	public void DestroyKinematic(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	private void DestroyPhysicsBodies(PhysicsBodiesModel physicsBodiesModel) { }

	public void DestroyStatic(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

