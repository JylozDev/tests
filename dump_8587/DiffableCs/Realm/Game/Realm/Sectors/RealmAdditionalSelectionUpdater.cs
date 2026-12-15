namespace Game.Realm.Sectors;

public class RealmAdditionalSelectionUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmAdditionalSelection _view; //Field offset: 0x18
	private readonly RealmGridView _gridView; //Field offset: 0x20
	private readonly TierViewDescriptions _tierViewDescriptions; //Field offset: 0x28
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x30
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x38
	private Nullable<Boolean> _isSelected; //Field offset: 0x40
	private Nullable<Boolean> _isHovered; //Field offset: 0x42
	private float _normalizedDistance; //Field offset: 0x44

	public RealmAdditionalSelectionUpdater(GlobalModel globalModel, RealmModel realmModel, RealmAdditionalSelection view, RealmGridView gridView, TierViewDescriptions tierViewDescriptions) { }

	private bool IsSelectionSelected(RealmSelection selection) { }

	public override void Update() { }

}

