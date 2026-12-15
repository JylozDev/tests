namespace Game.Battle.EntityModel.StorageBox.Updaters;

public class StorageBoxViewUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public StorageBoxViewUpdater(GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, StorageBoxModel storageBoxModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable, StorageBoxView view) { }

	public override void Update() { }

}

