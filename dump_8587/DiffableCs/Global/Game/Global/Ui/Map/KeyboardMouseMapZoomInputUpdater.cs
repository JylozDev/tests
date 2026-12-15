namespace Game.Global.UI.Map;

public class KeyboardMouseMapZoomInputUpdater : IUpdater
{
	private readonly MapModel _mapModel; //Field offset: 0x10
	private readonly MapViewDescription _mapViewDescription; //Field offset: 0x18
	private readonly InputAction _zoomOut; //Field offset: 0x20
	private readonly InputAction _zoomIn; //Field offset: 0x28
	private readonly InputAction _pointerPosition; //Field offset: 0x30
	private readonly PointerButtonView _hoverArea; //Field offset: 0x38
	private readonly bool _hasHoverArea; //Field offset: 0x40

	public KeyboardMouseMapZoomInputUpdater(BattleActions inputActions, MapModel mapModel, MapViewDescription mapViewDescription, PointerButtonView hoverArea = null) { }

	public override void Update() { }

}

