namespace Game.Battle.Entities.Trader.Dialog;

public class ClickBarterRecipeInputUpdater : IUpdater
{
	private readonly InputActions _inputActions; //Field offset: 0x10
	private readonly Action<Int32> _onClickAction; //Field offset: 0x18
	private readonly List<RectTransform> _rectTransforms; //Field offset: 0x20
	private readonly RectTransform _viewport; //Field offset: 0x28
	private readonly InputAction _selectionAction; //Field offset: 0x30

	public ClickBarterRecipeInputUpdater(InputAction selectionAction, InputActions inputActions, Action<Int32> onClickAction, List<RectTransform> rectTransforms, RectTransform viewport) { }

	public override void Update() { }

}

