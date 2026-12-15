namespace Game.Battle.Achievement;

public class AchievementTooltipViewUpdater : IUpdater
{
	private readonly AchievementsDialogModel _dialogModel; //Field offset: 0x10
	private readonly AchievementSticker[] _stickers; //Field offset: 0x18
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x20
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x28
	private readonly MapView _mapView; //Field offset: 0x30
	private readonly AchievementTooltipView _view; //Field offset: 0x38
	private readonly TooltipPositionSettings _positionSettings; //Field offset: 0x40
	private bool _isShown; //Field offset: 0x70
	private string _shownId; //Field offset: 0x78
	private Vector2 _shownScreenPosition; //Field offset: 0x80
	private Vector2 _shownSize; //Field offset: 0x88

	public AchievementTooltipViewUpdater(AchievementsDialogModel dialogModel, AchievementSticker[] stickers, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent, MapView mapView, AchievementTooltipView view) { }

	private void Show(AchievementSticker sticker) { }

	public override void Update() { }

	private void UpdatePosition() { }

}

