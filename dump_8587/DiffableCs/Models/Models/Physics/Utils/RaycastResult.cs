namespace Models.Physics.Utils;

public class RaycastResult
{
	public int HitCount; //Field offset: 0x10
	public RaycastHit[] Hits; //Field offset: 0x18

	public RaycastResult(int capacity = 8) { }

}

