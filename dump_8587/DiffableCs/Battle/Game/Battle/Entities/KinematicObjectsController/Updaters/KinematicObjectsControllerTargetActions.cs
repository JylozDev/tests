namespace Game.Battle.Entities.KinematicObjectsController.Updaters;

public class KinematicObjectsControllerTargetActions
{
	[CompilerGenerated]
	private struct <Switch>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public KinematicObjectsControllerTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x10
	private readonly KinematicObjectsControllerModel _kinematicObjectsController; //Field offset: 0x18
	private readonly BattleScreenContent _content; //Field offset: 0x20
	private readonly GlobalModel _globalModel; //Field offset: 0x28
	private readonly KinematicObjectsControllerView _view; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly SoundEmitter _soundEmitter; //Field offset: 0x40
	private bool _isRequesting; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TargetAction <SwitchState>k__BackingField; //Field offset: 0x50

	public TargetAction SwitchState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public KinematicObjectsControllerTargetActions(KinematicObjectsControllerModel kinematicObjectsController, IRoomConnection battleRoomConnection, BattleScreenContent content, GlobalModel globalModel, GlobalScreenContent globalContent, KinematicObjectsControllerView view, IBattleEntitiesModel battleEntitiesModel) { }

	[CompilerGenerated]
	public TargetAction get_SwitchState() { }

	[AsyncStateMachine(typeof(<Switch>d__9))]
	private void Switch() { }

	private void Unavailable(LocalizedString localizedString, PersonalNotificationActionIds id = 0) { }

}

