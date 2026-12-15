namespace Models.Models.RealmImprisonmentYears;

public class RealmImprisonmentYearsModel
{
	private readonly ImprisonmentYearsRegistryData _data; //Field offset: 0x10
	private readonly List<Int32> _expiredRealmIds; //Field offset: 0x18
	private readonly List<RegionClusterDescription> _emptyRegions; //Field offset: 0x20

	public RealmImprisonmentYearsModel(ImprisonmentYearsRegistryData data) { }

	public void Clear() { }

	public int GetYears(RegionClusterDescription region, int realmId) { }

	private void RemoveExpired(long now) { }

	private void RemoveExpired(RegionImprisonmentYearsData regionImprisonmentYears, long now) { }

	public void Set(RegionClusterDescription region, int realmId, long realmStartTs, RealmVersion realmVersion, int years, long now) { }

	private bool TryGetRealm(RegionClusterDescription region, int realmId, out RealmImprisonmentYearsData realmImprisonmentYears) { }

	public bool TrySetYears(RegionClusterDescription region, int realmId, int years) { }

}

