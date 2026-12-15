namespace Game.Battle.Achievement;

public class AchievementsDialogInputUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public string id; //Field offset: 0x10
		public AchievementsDialogInputUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <.ctor>b__0(PointerButtonView button) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly AchievementsDialogModel _dialogModel; //Field offset: 0x18
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x20
	private readonly MapView _mapView; //Field offset: 0x28
	private readonly AchievementSticker[] _stickers; //Field offset: 0x30
	private readonly List<IUpdater> _updaters; //Field offset: 0x38
	private float _wasZoom; //Field offset: 0x40

	public AchievementsDialogInputUpdater(GlobalModel globalModel, AchievementsDialogModel dialogModel, SkinCenterModel skinCenterModel, AchievementsDialogView view, AchievementSticker[] stickers, InputActions inputActions) { }

	private void ClearSelection(PointerButtonView button) { }

	private void ClearSelectionOnMapMove() { }

	private void CloseDialog() { }

	private void OpenSkinCenter() { }

	private void Select(string id, PointerButtonView button) { }

	public override void Update() { }

}

