namespace Models.HitBox.SphereCast.Data;

public class HitBoxSphereCastBroadPhaseResult
{
	public int HitBoxCount; //Field offset: 0x10
	public Int32[] HitBoxes; //Field offset: 0x18
	public PhysicsBodyId[] Bodies; //Field offset: 0x20

	public HitBoxSphereCastBroadPhaseResult(int capacity = 8) { }

}

