namespace Game.Battle.EntityModel.Loot;

public class LootEntityModelUpdater : IUpdater
{
	private readonly LootClientModel _client; //Field offset: 0x10
	private readonly IUpdater _noDataUpdater; //Field offset: 0x18
	private readonly IUpdater _updater; //Field offset: 0x20

	public LootEntityModelUpdater(LootEntityModel entityModel, IDataTickModel dataTickModel, TimeModel time, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

