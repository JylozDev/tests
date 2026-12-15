namespace Models.Physics.Rules;

public class HubPhysicsRules : IPhysicsRules
{

	public HubPhysicsRules() { }

	public override IBroadPhaseCallback BuildBroadPhaseCallback(PhysicsBodiesModel physicsBodiesModel) { }

	public override INarrowPhaseCallback BuildNarrowPhaseCallback(PhysicsBodiesModel physicsBodiesModel) { }

}

