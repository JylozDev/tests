namespace Game.Battle.Emotion.InputHandlers;

public class ClickPointerHoverSectorInputUpdater : IUpdater
{
	private readonly PointerHoverButtonView _pointerHoverButtonView; //Field offset: 0x10
	private readonly SectorInputModel _sectorInputModel; //Field offset: 0x18
	private readonly ActionInputsUpdater _updater; //Field offset: 0x20

	public ClickPointerHoverSectorInputUpdater(PointerHoverButtonView pointerHoverButtonView, SectorInputModel sectorInputModel, InputAction[] inputActions = null) { }

	private void Select(int index) { }

	public override void Update() { }

}

