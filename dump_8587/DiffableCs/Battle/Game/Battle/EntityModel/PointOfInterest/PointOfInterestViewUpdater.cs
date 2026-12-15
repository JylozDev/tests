namespace Game.Battle.EntityModel.PointOfInterest;

public class PointOfInterestViewUpdater : IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x10

	public PointOfInterestViewUpdater(PointOfInterestEntityModel entityModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, SoundEmitter soundEmitter, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

}

