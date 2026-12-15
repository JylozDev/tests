namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog;

public class RouletteTakeAllInteractableUpdater : UpdaterPoolItem, IUpdater
{
	private CharacterRouletteRewardModel _rouletteRewardModel; //Field offset: 0x20
	private IInventoryModel _playerInventory; //Field offset: 0x28
	private ChangedSlotsInventoryModel _rouletteChangedSlotsInventoryModel; //Field offset: 0x30
	private ChangedSlotsInventoryModel _playerChangedSlotsInventoryModel; //Field offset: 0x38
	private ITakeAllView _view; //Field offset: 0x40

	public RouletteTakeAllInteractableUpdater() { }

	public static bool CanTakeReward(CharacterRouletteRewardModel rouletteRewardModel, IInventoryModel playerInventory) { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public RouletteTakeAllInteractableUpdater Init(CharacterRouletteRewardModel rouletteRewardModel, IInventoryModel playerInventory, ChangedSlotsInventoryModel rouletteChangedSlotsInventoryModel, ChangedSlotsInventoryModel playerChangedSlotsInventoryModel, ITakeAllView view) { }

	protected virtual void OnUpdate() { }

}

