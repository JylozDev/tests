namespace Game.Battle;

public class SpawnHelicopterUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <CheatSpawnHelicopter>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SpawnHelicopterUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IRoomConnections _roomConnections; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly CheatSpawnHelicopterModel _cheatSpawnHelicopterModel; //Field offset: 0x28

	public SpawnHelicopterUpdater(IRoomConnections roomConnections, BattleModel battleModel) { }

	[AsyncStateMachine(typeof(<CheatSpawnHelicopter>d__6))]
	private void CheatSpawnHelicopter() { }

	public override void Update() { }

}

