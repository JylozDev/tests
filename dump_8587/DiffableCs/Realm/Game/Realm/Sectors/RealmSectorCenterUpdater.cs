namespace Game.Realm.Sectors;

public class RealmSectorCenterUpdater : IUpdater
{
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x10
	private readonly RealmModel _realmModel; //Field offset: 0x18
	private readonly SectorDescription _sectorDescription; //Field offset: 0x20
	private readonly RealmSectorCenterView _cellsView; //Field offset: 0x28
	private readonly TierViewDescriptions _tierViewDescriptions; //Field offset: 0x30
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x38
	private readonly bool _hasUnlockAnimation; //Field offset: 0x40
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x48
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x50
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x58
	private bool _isUpdated; //Field offset: 0x60
	private bool _isConquestSector; //Field offset: 0x61
	private bool _isHovered; //Field offset: 0x62
	private Color _cellsColor; //Field offset: 0x64
	private readonly bool _isBurned; //Field offset: 0x74
	private bool _hasAnyOwners; //Field offset: 0x75

	public RealmSectorCenterUpdater(GlobalModel globalModel, RealmModel realmModel, RealmSectorCenterView cellsView, SectorDescription description, bool isBurned, TierViewDescriptions tierViewDescriptions) { }

	private void GetOutlineParams(out float outlineWidth, out Color outlineColor, out Color cellsColor, out bool isHovered, out bool isSelected) { }

	public override void Update() { }

	private void UpdateScrollSound(bool isHovered) { }

}

