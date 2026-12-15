namespace Game.Realm.Sectors;

public class RealmSectorUpdater : IUpdater
{
	private readonly SettlementOwnersModel _settlementOwnersModel; //Field offset: 0x10
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x18
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly RealmModel _realmModel; //Field offset: 0x30
	private readonly SectorDescription _sectorDescription; //Field offset: 0x38
	private readonly RealmCellsView _cellsView; //Field offset: 0x40
	private readonly TierViewDescriptions _tierViewDescriptions; //Field offset: 0x48
	private readonly RealmCellViewModel[] _cachedColors; //Field offset: 0x50
	private readonly IRealmInfoSourceModel _realmInfoSourceModel; //Field offset: 0x58
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x60
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x68
	private int _playerOwnedSettlementsAmount; //Field offset: 0x70
	private readonly bool _canBuySettlement; //Field offset: 0x74
	private bool _isUpdated; //Field offset: 0x75
	private bool _isStreamerMode; //Field offset: 0x76
	private bool _isHovered; //Field offset: 0x77
	private float _normalizedDistance; //Field offset: 0x78

	public RealmSectorUpdater(GlobalModel globalModel, RealmModel realmModel, SectorDescription sectorDescription, RealmCellsView cellsView, TierViewDescriptions tierViewDescriptions, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__18_0() { }

	private void GetCellParams(out float edgeWidth, out Color edgeColor) { }

	private void GetOutlineParams(out float outlineWidth, out Color outlineColor, out bool isHovered, out bool isSelected, out bool isSelectedByCamera) { }

	private Color GetSettlementColor(SettlementDescription settlement) { }

	private Color GetSettlementColorNoAlpha(SettlementDescription settlement) { }

	private RealmCellViewModel[] GetSettlementColors() { }

	private void OnChanged() { }

	public override void Update() { }

	private void UpdateScrollSound(bool isHovered) { }

}

