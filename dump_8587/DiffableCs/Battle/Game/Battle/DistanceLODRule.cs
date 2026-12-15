namespace Game.Battle;

public class DistanceLODRule : LODRule
{
	private readonly Func<Single> _sqrDistanceFunc; //Field offset: 0x10
	private readonly float _sqrMaxDistance; //Field offset: 0x18

	public DistanceLODRule(float maxDistance, Func<Single> sqrDistanceFunc) { }

	public virtual bool CanUpdate() { }

}

