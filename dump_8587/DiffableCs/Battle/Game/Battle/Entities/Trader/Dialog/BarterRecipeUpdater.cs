namespace Game.Battle.Entities.Trader.Dialog;

public class BarterRecipeUpdater : IUpdater
{
	private readonly RecipeScrollerModel _scrollerModel; //Field offset: 0x10
	private readonly BarterRecipeDescription _description; //Field offset: 0x18
	private readonly BarterRecipeView _recipeView; //Field offset: 0x20
	private readonly IInventoryModel _inventory; //Field offset: 0x28
	private readonly int _recipeIndex; //Field offset: 0x30
	private readonly KeyValuePair<InventoryItemDescription, Int32>[] _items; //Field offset: 0x38
	private readonly NumberSuffixViewDescriptions _numberSuffixViewDescriptions; //Field offset: 0x40

	public BarterRecipeUpdater(BarterRecipeDescription description, int recipeIndex, BattleModel battleModel, BarterRecipeView view, GlobalScreenContent globalScreenContent, IInventoryModel inventory, PointerButtonsItemModel itemsForTooltip, IComponentInstantiateContent<Transform> requiredForCollectionTemplate, IComponentInstantiateContent<InventoryItemCumulativeView> cumulativeTemplate, IRegisterDisposable disposable) { }

	private void SetProgressLabel(int index) { }

	public override void Update() { }

}

