namespace Models.Physics.SphereCast.Data;

public class SphereCastResult
{
	public int HitCount; //Field offset: 0x10
	public SphereCastHit[] Hits; //Field offset: 0x18

	public SphereCastResult(int capacity = 8) { }

}

