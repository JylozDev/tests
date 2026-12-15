namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeCollisionPointUpdater : UpdaterPoolItem, IUpdater
{
	private const float _collisionPointEps = 0,1; //Field offset: 0x0
	private const float _collisionPointSqrEps = 0,01; //Field offset: 0x0
	private GrenadeDataInterpolationModel _interpolationModel; //Field offset: 0x20
	private GrenadeCollisionPointModel _collisionPoint; //Field offset: 0x28
	private PhysicsSceneModel _physicsSceneModel; //Field offset: 0x30
	private HitBoxesModel _hitBoxesModel; //Field offset: 0x38
	private PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x40
	private RaycastModel _raycastModel; //Field offset: 0x48

	public GrenadeCollisionPointUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeCollisionPointUpdater Init(GrenadeDataInterpolationModel interpolationModel, GrenadeCollisionPointModel collisionPoint, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, PhysicsBodiesModel physicsBodiesModel, RaycastModel raycastModel) { }

	protected virtual void OnUpdate() { }

}

