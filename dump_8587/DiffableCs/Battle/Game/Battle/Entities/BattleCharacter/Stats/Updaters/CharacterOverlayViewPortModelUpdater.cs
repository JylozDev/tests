namespace Game.Battle.Entities.BattleCharacter.Stats.Updaters;

public class CharacterOverlayViewPortModelUpdater : IUpdater
{
	private const float BOUNDS_TOLERANCE = 0,01; //Field offset: 0x0
	private readonly Camera _camera; //Field offset: 0x10
	private readonly RectTransform _rectCanvas; //Field offset: 0x18
	private readonly RectTransform _parentContainer; //Field offset: 0x20
	private readonly IRegisterDisposable _registerDisposable; //Field offset: 0x28
	private readonly OverlayModel _overlayModel; //Field offset: 0x30

	public CharacterOverlayViewPortModelUpdater(Camera camera, RectTransform rectCanvas, RectTransform parentContainer, OverlayModel overlayModel) { }

	private VisibleState GetVisibleState(CharacterStatus status, Vector3 position, bool isShowInBorder, out bool inScreen, out Vector2 anchoredPosition) { }

	public override void Update() { }

}

