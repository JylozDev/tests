namespace Game.Global.UI.Map;

public class MapMultiTouchInputUpdater : IUpdater
{
	private const float _eps = 0,01; //Field offset: 0x0
	private readonly MapModel _mapModel; //Field offset: 0x10
	private readonly MapView _mapView; //Field offset: 0x18
	private readonly InputAction _touchFirstPosition; //Field offset: 0x20
	private readonly InputAction _touchSecondPosition; //Field offset: 0x28
	private readonly InputAction _secondContactPress; //Field offset: 0x30
	private readonly InputAction _secondContactRelease; //Field offset: 0x38
	private bool _isZoomed; //Field offset: 0x40
	private float _oldLen; //Field offset: 0x44
	private Vector2 _normalizedPosition; //Field offset: 0x48
	private Vector2 _touchCenterPosition; //Field offset: 0x50

	public MapMultiTouchInputUpdater(BattleActions inputActionsBattle, MapModel mapModel, MapView mapView) { }

	private Vector2 GetTouchCenterPosition(Vector2 firstPosition, Vector2 secondPosition) { }

	private void StopZoom() { }

	public override void Update() { }

}

