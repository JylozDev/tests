namespace Models.Physics.Rules;

public class DefaultPhysicsRules : IPhysicsRules
{

	public DefaultPhysicsRules() { }

	public override IBroadPhaseCallback BuildBroadPhaseCallback(PhysicsBodiesModel physicsBodiesModel) { }

	public override INarrowPhaseCallback BuildNarrowPhaseCallback(PhysicsBodiesModel physicsBodiesModel) { }

}

