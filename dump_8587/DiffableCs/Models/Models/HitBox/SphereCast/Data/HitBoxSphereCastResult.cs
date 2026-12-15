namespace Models.HitBox.SphereCast.Data;

public class HitBoxSphereCastResult
{
	public int HitCount; //Field offset: 0x10
	public HitBoxSphereCastHit[] Hits; //Field offset: 0x18

	public HitBoxSphereCastResult(int capacity = 8) { }

}

