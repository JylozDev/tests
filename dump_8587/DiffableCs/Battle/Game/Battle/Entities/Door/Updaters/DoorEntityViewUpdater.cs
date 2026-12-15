namespace Game.Battle.Entities.Door.Updaters;

public class DoorEntityViewUpdater : IStoppedUpdater, IUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x10

	public DoorEntityViewUpdater(DoorModel doorModel, DoorEntityView doorEntityView, BattleModel battleModel, DoorViewDescription doorViewDescription, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable, GlobalScreenContent globalScreenContent) { }

	public override void Stop() { }

	public override void Update() { }

}

