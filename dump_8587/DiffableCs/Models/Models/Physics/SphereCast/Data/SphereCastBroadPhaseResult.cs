namespace Models.Physics.SphereCast.Data;

public class SphereCastBroadPhaseResult
{
	public int BodiesCount; //Field offset: 0x10
	public PhysicsBodyId[] Bodies; //Field offset: 0x18

	public SphereCastBroadPhaseResult(int capacity = 8) { }

}

