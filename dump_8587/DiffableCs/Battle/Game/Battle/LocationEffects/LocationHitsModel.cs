namespace Game.Battle.LocationEffects;

public class LocationHitsModel
{
	private readonly List<LocationHit> _added; //Field offset: 0x10

	public List<LocationHit> Added
	{
		 get { } //Length: 5
	}

	public LocationHitsModel() { }

	public void AddHit(PhysicsBodyId hitBodyId, Vector3 hitPosition, Vector3 hitNormal, WeaponDescription weapon, byte surfaceType, bool isPlayerOwner, bool enableImpactPoint, bool isFirstShot) { }

	public void AddPlayerHit(PhysicsBodyId hitBodyId, Vector3 hitPosition, Vector3 hitNormal, WeaponDescription weapon, byte surfaceType, bool isPlayerOwner, bool enableImpactPoint, bool isHeadshot, bool isFirstShot) { }

	public void Clear() { }

	public List<LocationHit> get_Added() { }

}

