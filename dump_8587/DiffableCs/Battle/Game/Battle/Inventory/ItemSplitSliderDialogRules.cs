namespace Game.Battle.Inventory;

public class ItemSplitSliderDialogRules
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public ItemSplitSliderDialogRules <>4__this; //Field offset: 0x10
		public SliderInputFieldModel sliderModel; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		internal void <OpenInputSliderDialog>b__0() { }

	}

	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x10
	private readonly InventoryModels _inventoryModels; //Field offset: 0x18
	private readonly ItemSplitModel _itemSplitModel; //Field offset: 0x20
	private readonly ItemMoveModel _itemMoveModel; //Field offset: 0x28
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x30
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x38
	private readonly InventorySelectedModel _inventorySelectedModel; //Field offset: 0x40
	private readonly PlayerEntityModel _playerEntityModel; //Field offset: 0x48

	public ItemSplitSliderDialogRules(ModalDialogModel modalDialogModel, InventoryModels inventoryModels, PlayerEntityModel playerEntityModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent) { }

	private void OnClosedModalDialog() { }

	public void OpenInputSliderDialog(int minSliderValue, int maxSliderValue, int currentSliderValue, InventoryItemDescription itemDescription, InputActions inputActions) { }

	private void Split(SliderInputFieldModel model) { }

}

