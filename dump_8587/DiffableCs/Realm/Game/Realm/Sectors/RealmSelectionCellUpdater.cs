namespace Game.Realm.Sectors;

public class RealmSelectionCellUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmGridView _view; //Field offset: 0x18
	private readonly TierViewDescriptions _tierViewDescriptions; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x30
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x38
	[CanBeNull]
	private RealmSelection _hoverSelection; //Field offset: 0x40

	public RealmSelectionCellUpdater(GlobalModel globalModel, RealmModel realmModel, RealmGridView view, TierViewDescriptions tierViewDescriptions) { }

	private bool TryGetSelectionPosition(RealmSelection selection, out Vector3 position) { }

	public override void Update() { }

	private void UpdateHover(RealmSelection visibleSelection) { }

	private void UpdateScrollSound(RealmSelection selection) { }

	private void UpdateSelection(RealmSelection visibleSelection) { }

}

