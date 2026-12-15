namespace Game.Battle.Entities.KinematicObjectsController.Updaters;

public class KinematicObjectsControllerEntityViewUpdater : IStoppedUpdater, IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x18
	private readonly KinematicObjectsControllerEntityModel _entityModel; //Field offset: 0x20
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x28
	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x30
	private readonly GlobalModel _globalModel; //Field offset: 0x38
	private readonly BattleScreenContent _content; //Field offset: 0x40
	private readonly GlobalScreenContent _globalContent; //Field offset: 0x48
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x50
	private readonly IRegisterDisposable _registerDisposable; //Field offset: 0x58

	public KinematicObjectsControllerEntityViewUpdater(KinematicObjectsControllerEntityModel entityModel, LocationScreenViewModel locationScreenViewModel, IRoomConnection battleRoomConnection, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent content, GlobalScreenContent globalContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	private KinematicObjectsControllerView GetViews(int kinematicIndex, PlotSlotDescription plotSlotDescription) { }

	private bool IsValidByCompoundWall(int kinematicIndex, PlotSlotDescription plotSlotDescription) { }

	private bool IsValidByMainBuild(int kinematicIndex, PlotSlotDescription plotSlotDescription) { }

	private void RegisterZoneTarget(KinematicObjectsControllerView view, TargetObjectView targetObjectView, KinematicObjectsControllerTargetActions actions, PlotSlotModel plotSlotModel) { }

	public override void Stop() { }

	private void TryInit() { }

	public override void Update() { }

}

