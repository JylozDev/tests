namespace Game.Battle.InventoryContainer;

public class UseItemModelUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public PocketItemMoveContext <pocketItemMoveContext>5__2; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal bool <ItemUse>b__0(QuickSlotDescription slot) { }

	}

	private UseItemModel _useItemModel; //Field offset: 0x20
	private BattleInputModel _battleInputModel; //Field offset: 0x28
	private BattleCharacterModel _battleCharacterModel; //Field offset: 0x30
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private UnavailableTargetActionsKeys _unavailableTargetActionsKeys; //Field offset: 0x40
	private InBattleSettingsModel _inBattleSettingsModel; //Field offset: 0x48

	public UseItemModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public UseItemModelUpdater Init(GlobalModel globalModel, UseItemModel useItemModel, BattleInputModel battleInputModel, BattleCharacterModel battleCharacterModel, UnavailableTargetActionsKeys unavailableTargetActionsKeys) { }

	private void InventoryItemInput(IItemMoveContext from, IItemMoveContext to) { }

	private void ItemUse(IItemMoveContext from) { }

	protected virtual void OnUpdate() { }

	private void WeaponReloading(IItemMoveContext from, IItemMoveContext to) { }

}

