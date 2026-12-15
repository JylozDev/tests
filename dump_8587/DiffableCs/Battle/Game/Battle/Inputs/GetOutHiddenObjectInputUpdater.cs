namespace Game.Battle.Inputs;

public class GetOutHiddenObjectInputUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <StartGetOut>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GetOutHiddenObjectInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly InputModel _getOutHideObjectInputModel; //Field offset: 0x18
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x20
	private bool _isRequesting; //Field offset: 0x28

	public GetOutHiddenObjectInputUpdater(IBattleEntitiesModel battleEntitiesModel, IRoomConnection roomConnectionsBattle, InputModel getOutHideObjectInputModel) { }

	[AsyncStateMachine(typeof(<StartGetOut>d__6))]
	private void StartGetOut() { }

	public override void Update() { }

}

