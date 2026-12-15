namespace Models.Systems;

public class RegisterSpecialCollisionsSystem : IUpdateSystem
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x18
	private readonly SpecialCollisionsModel _specialCollisionsModel; //Field offset: 0x20

	public RegisterSpecialCollisionsSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, SpecialCollisionsModel specialCollisionsModel) { }

	public override void Update(ITick tick) { }

}

