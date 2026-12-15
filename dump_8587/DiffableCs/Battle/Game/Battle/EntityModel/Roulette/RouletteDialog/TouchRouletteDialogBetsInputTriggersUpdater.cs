namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class TouchRouletteDialogBetsInputTriggersUpdater : IUpdater
{
	private readonly RouletteDialogModel _dialogModel; //Field offset: 0x10
	private readonly PointerButtonView _pointerSceneView; //Field offset: 0x18
	private readonly RouletteView _rouletteView; //Field offset: 0x20
	private readonly Camera _camera; //Field offset: 0x28
	private readonly RouletteViewDescriptions _rouletteViewDescriptions; //Field offset: 0x30
	private bool _lastTouchIsTriggered; //Field offset: 0x38

	public TouchRouletteDialogBetsInputTriggersUpdater(RouletteDialogModel dialogModel, PointerButtonView pointerSceneView, RouletteView rouletteView, BattleScreenContent battleScreenContent) { }

	public override void Update() { }

	private void UpdateClick() { }

	private void UpdateHover() { }

}

