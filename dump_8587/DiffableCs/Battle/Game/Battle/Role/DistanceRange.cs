namespace Game.Battle.Role;

public struct DistanceRange
{
	public float Show; //Field offset: 0x0
	public float Hide; //Field offset: 0x4

	public bool IsInRange(float distance, bool wasInRange) { }

	public DistanceRange Sqr() { }

}

