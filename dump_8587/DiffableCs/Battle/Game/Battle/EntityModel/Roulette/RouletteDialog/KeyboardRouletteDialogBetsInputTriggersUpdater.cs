namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class KeyboardRouletteDialogBetsInputTriggersUpdater : IUpdater
{
	private readonly RouletteDialogModel _dialogModel; //Field offset: 0x10
	private readonly PointerButtonView _pointerSceneView; //Field offset: 0x18
	private readonly RouletteView _rouletteView; //Field offset: 0x20
	private readonly Camera _camera; //Field offset: 0x28
	private Nullable<Vector2> _lastCursorPosition; //Field offset: 0x30

	public KeyboardRouletteDialogBetsInputTriggersUpdater(RouletteDialogModel dialogModel, PointerButtonView pointerSceneView, RouletteView rouletteView, Camera camera) { }

	public override void Update() { }

}

