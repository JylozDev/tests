namespace Game.Battle.Entities.BreakableEffect.Views;

public class LocationBreakableEffectsSet
{
	[SerializeField]
	public LocationBreakableEffect[] LocationBreakableEffects; //Field offset: 0x10
	[SerializeField]
	private Vector3 ResetZoneMin; //Field offset: 0x18
	[SerializeField]
	private Vector3 ResetZoneMax; //Field offset: 0x24

	public AABB ResetZoneAabb
	{
		 get { } //Length: 207
		 set { } //Length: 68
	}

	public LocationBreakableEffectsSet() { }

	public AABB get_ResetZoneAabb() { }

	public void set_ResetZoneAabb(AABB value) { }

}

