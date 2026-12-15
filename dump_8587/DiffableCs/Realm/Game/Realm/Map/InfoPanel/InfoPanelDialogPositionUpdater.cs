namespace Game.Realm.Map.InfoPanel;

public class InfoPanelDialogPositionUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmGridView _gridView; //Field offset: 0x18
	private readonly Camera _camera; //Field offset: 0x20
	private readonly RectTransform _view; //Field offset: 0x28
	private readonly InfoPanelDialogModel _model; //Field offset: 0x30
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x38
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x40
	private RealmSelection _selection; //Field offset: 0x48
	private HorizontalAnchor _horizontalAnchor; //Field offset: 0x50
	private bool _wasInScreen; //Field offset: 0x54

	public InfoPanelDialogPositionUpdater(RealmModel realmModel, RealmInfoPanelDialogView view, RealmGridView gridView, Camera camera, GameSettingsModel gameSettings, StreamerModeModel streamerModeModel) { }

	public override void Update() { }

}

