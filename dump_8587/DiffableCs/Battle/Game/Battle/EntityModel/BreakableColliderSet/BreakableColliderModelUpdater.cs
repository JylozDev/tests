namespace Game.Battle.EntityModel.BreakableColliderSet;

public class BreakableColliderModelUpdater : IUpdater
{
	private readonly BreakableColliderModel _breakableColliderModel; //Field offset: 0x10
	private readonly WindowModels _windowModels; //Field offset: 0x18
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x20
	private bool _isBroken; //Field offset: 0x28

	public BreakableColliderModelUpdater(BreakableColliderModel breakableColliderModel, WindowModels windowModels, PhysicsSceneModel physicsSceneModel) { }

	public override void Update() { }

	private void UpdatePhysics() { }

	private void UpdateState(bool isBroken) { }

}

