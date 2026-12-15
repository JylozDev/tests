namespace Models.Physics.Rules;

public class PrisonPhysicsRules : IPhysicsRules
{

	public PrisonPhysicsRules() { }

	public override IBroadPhaseCallback BuildBroadPhaseCallback(PhysicsBodiesModel physicsBodiesModel) { }

	public override INarrowPhaseCallback BuildNarrowPhaseCallback(PhysicsBodiesModel physicsBodiesModel) { }

}

