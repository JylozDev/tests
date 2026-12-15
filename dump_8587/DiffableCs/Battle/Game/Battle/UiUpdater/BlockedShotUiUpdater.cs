namespace Game.Battle.UiUpdater;

public class BlockedShotUiUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly ShotBlockedModel _shotBlockedModel; //Field offset: 0x18
	private readonly Camera _camera; //Field offset: 0x20
	private readonly RectTransform _rectCanvas; //Field offset: 0x28
	private readonly RectTransform _parent; //Field offset: 0x30
	private readonly Image _blockedShotMarker; //Field offset: 0x38
	private readonly RectTransform _rect; //Field offset: 0x40
	private readonly float _alphaChangeSpeed; //Field offset: 0x48
	private readonly float _positionChangeSpeed; //Field offset: 0x4C
	private readonly Vector2 _defaultPosition; //Field offset: 0x50
	private readonly WeaponViewDescriptions _weaponViewDescriptions; //Field offset: 0x58
	private Vector2 _currentPosition; //Field offset: 0x60
	private float _alpha; //Field offset: 0x68
	private bool _isVisible; //Field offset: 0x6C

	public BlockedShotUiUpdater(BattleModel battleModel, WeaponViewDescriptions weaponViewDescriptions, Camera camera, RectTransform rectCanvas, Image blockedShotMarker) { }

	public override void Update() { }

	private void UpdateView() { }

}

