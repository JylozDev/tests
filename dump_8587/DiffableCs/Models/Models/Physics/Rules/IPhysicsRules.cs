namespace Models.Physics.Rules;

public interface IPhysicsRules
{

	public IBroadPhaseCallback BuildBroadPhaseCallback(PhysicsBodiesModel physicsBodiesModel) { }

	public INarrowPhaseCallback BuildNarrowPhaseCallback(PhysicsBodiesModel physicsBodiesModel) { }

}

