namespace Game.Realm.Sectors;

public class RealmSectorSettlementCellsUpdater : IUpdater
{
	private readonly SectorDescription _sectorDescription; //Field offset: 0x10
	private readonly RealmCellsView _sectorView; //Field offset: 0x18
	private readonly Material _defaultPopulationMaterial; //Field offset: 0x20
	private readonly Material _selfPopulationMaterial; //Field offset: 0x28
	private readonly IRealmInfoSourceModel _realmInfoSourceModel; //Field offset: 0x30
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x38
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x40
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x48
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x50
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x58
	private bool _isInitialized; //Field offset: 0x60
	private bool _isStreamerMode; //Field offset: 0x61
	private readonly RealmVersion _realmVersion; //Field offset: 0x64
	private readonly int _settlementsCount; //Field offset: 0x68

	public RealmSectorSettlementCellsUpdater(GlobalModel globalModel, SectorDescription sectorDescription, RealmCellsView sectorView, Material defaultPopulationMaterial, Material selfPopulationMaterial) { }

	public override void Update() { }

}

