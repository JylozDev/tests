namespace Game.Battle.Inventory.Progress;

public class InventoryProgressItemModelUpdater : IUpdater
{
	private enum ProgressType : int
	{
		None = 0,
		FromQuickSlot = 1,
		WeaponReload = 2,
		InventoryUsing = 3,
	}

	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly InventoryProgressWeaponUpdater _progressWeaponUpdater; //Field offset: 0x18
	private readonly InventoryProgressQuickSlotUpdater _progressQuickSlotUpdater; //Field offset: 0x20
	private readonly InventoryProgressUseFromInventoryUpdater _progressUseFromInventoryUpdater; //Field offset: 0x28
	private ProgressType _type; //Field offset: 0x30
	private IUpdater _updaterByState; //Field offset: 0x38

	public InventoryProgressItemModelUpdater(INow now, IRegisterDisposable registerDisposable, IBattleEntitiesModel battleEntitiesModel) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	private ProgressType GetProgressType(BattleCharacterModel battleCharacterModel) { }

	public override void Update() { }

}

