namespace Game.Realm.Map.Ownership;

public class RealmMapOwnershipModelUpdater : IUpdater
{
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x10
	private readonly RealmMapOwnershipChangesModel _realmMapOwnershipChangesModel; //Field offset: 0x18
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x20
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x28
	private readonly IRealmInfoSourceModel _realmInfoSourceModel; //Field offset: 0x30
	private bool _initialCheckIsDone; //Field offset: 0x38
	private readonly RealmVersion _realmVersion; //Field offset: 0x3C

	public RealmMapOwnershipModelUpdater(GlobalModel globalModel, RealmModel realmModel) { }

	private void AddSector(SectorDescription sectorDescription, string clanId) { }

	private void AddSettlement(SectorDescription sectorDescription, SettlementDescription settlementDescription) { }

	private void ClearModel() { }

	private bool HasSeenSector(SectorDescription sectorDescription) { }

	private bool HasSeenSectorClan(SectorDescription sectorDescription, string clanId) { }

	private bool HasSeenSettlement(SectorDescription sectorDescription, SettlementDescription settlementDescription) { }

	private void RemoveSector(SectorDescription sectorDescription) { }

	private void RemoveSettlement(SectorDescription sectorDescription, SettlementDescription settlementDescription) { }

	public override void Update() { }

	private void UpdateModel() { }

	private void UpdateOwnership() { }

	private void UpdateSectorOwnership(SectorDescription sectorDescription) { }

	private void UpdateSettlementOwnership(SectorDescription sectorDescription) { }

}

