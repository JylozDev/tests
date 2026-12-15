namespace Models.Physics.Rules;

public class ShooterPhysicsRules : IPhysicsRules
{

	public ShooterPhysicsRules() { }

	public override IBroadPhaseCallback BuildBroadPhaseCallback(PhysicsBodiesModel physicsBodiesModel) { }

	public override INarrowPhaseCallback BuildNarrowPhaseCallback(PhysicsBodiesModel physicsBodiesModel) { }

}

