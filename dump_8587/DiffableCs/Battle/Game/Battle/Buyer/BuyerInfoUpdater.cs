namespace Game.Battle.Buyer;

public class BuyerInfoUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public BuyerInfoUpdater <>4__this; //Field offset: 0x10
		public int bonusPercent; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal void <UpdateView>b__0() { }

	}

	private BuyerDialogUpdaterView _view; //Field offset: 0x20
	private BattleModel _battleModel; //Field offset: 0x28
	private PlayerEntityModel _player; //Field offset: 0x30
	private IInventoryModel _inventoryModel; //Field offset: 0x38
	private BuyerDialogModel _buyerDialogModel; //Field offset: 0x40
	private int _prevPotencialLevelIndex; //Field offset: 0x48

	public BuyerInfoUpdater() { }

	private void CalculateCash(out int cash, out int bonusCash, out int finalCash, out int bonusPercent, out float progressLevel, out int potencialLevelIndex) { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuyerInfoUpdater Init(BuyerDialogUpdaterView view, BattleModel battleModel, PlayerEntityModel player, IInventoryModel inventoryModel, BuyerDialogModel buyerDialogModel) { }

	private bool IsSectorCenter() { }

	protected virtual void OnUpdate() { }

	private void UpdateView(int cash, int bonusPercent, int bonusCash, int finalCash, float progressLevel, int potencialLevelIndex) { }

}

