namespace Game.Battle.Entities.Roulette.RouletteBarter;

public class RouletteRecipeUpdater : UpdaterPoolItem, IUpdater
{
	private RouletteRecipeView _recipeView; //Field offset: 0x20
	private RecipeScrollerModel _recipeScrollModel; //Field offset: 0x28
	private IInventoryModel _playerInventory; //Field offset: 0x30
	private TabData<RouletteTab> _currentTab; //Field offset: 0x38
	private RouletteChipDescription _chipDescription; //Field offset: 0x40
	private int _recipeIndex; //Field offset: 0x48
	private InventoryItemDescription _cashItem; //Field offset: 0x50

	public RouletteRecipeUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public RouletteRecipeUpdater Init(RecipeScrollerModel recipeScrollModel, IInventoryModel playerInventory, TabData<RouletteTab> currentTab, RouletteChipDescription chipDescription, int recipeIndex, RouletteRecipeView view, PointerButtonsItemModel itemsForTooltip, InventoryItemViewDescriptions inventoryItemViewDescription) { }

	protected virtual void OnUpdate() { }

}

