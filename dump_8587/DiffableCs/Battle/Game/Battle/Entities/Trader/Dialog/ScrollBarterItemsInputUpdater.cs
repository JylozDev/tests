namespace Game.Battle.Entities.Trader.Dialog;

public class ScrollBarterItemsInputUpdater : IUpdater
{
	private readonly InputActions _inputActions; //Field offset: 0x10
	private readonly RecipeScrollerModel _scrollerModel; //Field offset: 0x18
	private readonly List<RectTransform> _recipeRectTransforms; //Field offset: 0x20
	private readonly List<PointerButtonView> _views; //Field offset: 0x28
	private readonly ScrollRect _scrollRect; //Field offset: 0x30
	private readonly int _capacity; //Field offset: 0x38
	private float _soundScrollCooldownEndTs; //Field offset: 0x3C
	private bool _isSoundRequested; //Field offset: 0x40

	public ScrollBarterItemsInputUpdater(InputActions inputActions, List<RectTransform> recipeRectTransforms, List<PointerButtonView> views, int capacity, RecipeScrollerModel scrollerModel, NoWheelScrollRect scrollRect) { }

	private void TrySelectIndex(int newIndex) { }

	public override void Update() { }

}

