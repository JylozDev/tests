namespace Game.Battle;

public class SpawnCarUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <CheatSpawnCar>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SpawnCarUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IRoomConnections _roomConnections; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly CheatSpawnCarModel _cheatSpawnCarModel; //Field offset: 0x28

	public SpawnCarUpdater(IRoomConnections roomConnections, BattleModel battleModel) { }

	[AsyncStateMachine(typeof(<CheatSpawnCar>d__6))]
	private void CheatSpawnCar() { }

	public override void Update() { }

}

