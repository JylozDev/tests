namespace Models.Models.WorldWaterZonesModel;

public interface IWorldWaterZonesModel
{

	public int Count
	{
		 get { } //Length: 0
	}

	public void Add(WaterZoneModel waterZone) { }

	public void Clear() { }

	public int get_Count() { }

	public bool IntersectionTest(PhysicsBodyId bodyId, bool useCachedContactsFromPhysics, bool excludeDecorative, out WaterZoneModel result) { }

	public void OverlapsQuery(in Vector3 min, in Vector3 max, bool excludeDecorative, List<PhysicsBodyId> result) { }

	public void Remove(WaterZoneModel waterZone) { }

	public bool TryGetOBB(PhysicsBodyId bodyId, out OBB obb) { }

}

