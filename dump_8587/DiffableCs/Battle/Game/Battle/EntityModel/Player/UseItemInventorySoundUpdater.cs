namespace Game.Battle.EntityModel.Player;

public class UseItemInventorySoundUpdater : IUpdater
{
	private readonly GameObject _soundEmitter; //Field offset: 0x10
	private readonly Event _soundEvent; //Field offset: 0x18
	private readonly InventoryProgressItemModel _inventoryProgressItemModel; //Field offset: 0x20
	private readonly UsableItemViewDescriptions _usableItemViewDescriptions; //Field offset: 0x28
	private readonly InventoryUseItemModel _inventoryUseItemModel; //Field offset: 0x30
	private bool _isUsing; //Field offset: 0x38
	private long _useTs; //Field offset: 0x40

	public UseItemInventorySoundUpdater(GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable, InventoryProgressItemModel inventoryProgressItemModel, UsableItemViewDescriptions usableItemViewDescriptions, InventoryUseItemModel inventoryUseItemModel) { }

	[CompilerGenerated]
	private void <.ctor>b__7_0() { }

	public override void Update() { }

}

