namespace Game.Battle.Inventory;

public class UnsetItemUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public UnsetItemUpdater <>4__this; //Field offset: 0x10
		public IItemMoveContext itemContext; //Field offset: 0x18
		public ModalDialogBuilder builder; //Field offset: 0x20

		public <>c__DisplayClass9_0() { }

		internal void <Update>g__OnPrimaryAction|0() { }

	}

	private readonly ItemMoveModel _model; //Field offset: 0x10
	private readonly UnsetItemMoveModel _unsetItemMoveModel; //Field offset: 0x18
	private readonly LaptopDialogModel _laptopDialogModel; //Field offset: 0x20
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x28
	private readonly InventoryKeys _inventoryKeys; //Field offset: 0x30
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x38
	private readonly InputActions _inputActions; //Field offset: 0x40
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x48

	public UnsetItemUpdater(BattleModel battleModel, ModalDialogModel modalDialogModel, InventoryKeys inventoryKeys, GlobalScreenContent globalScreenContent, InputActions inputActions, PlayerPrefsModel playerPrefsModel) { }

	private void OnUnset(IItemMoveContext from) { }

	public override void Update() { }

}

