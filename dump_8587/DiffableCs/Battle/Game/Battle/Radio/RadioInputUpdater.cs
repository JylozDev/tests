namespace Game.Battle.Radio;

public class RadioInputUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendChangeRadioStation>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public RadioInputUpdater <>4__this; //Field offset: 0x28
		public RadioStationModel radioStationModel; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly InputAction _action; //Field offset: 0x10
	private readonly IRoomConnection _connection; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly RadioStationViewDescriptions _viewDescriptions; //Field offset: 0x28
	private readonly IChangeBufferValue<Boolean> _streamerMode; //Field offset: 0x30
	private bool _isMessageSend; //Field offset: 0x38

	public RadioInputUpdater(InputAction action, IRoomConnection connection, IBattleEntitiesModel battleEntitiesModel, RadioStationViewDescriptions viewDescriptions, IChangeBufferValue<Boolean> streamerMode) { }

	[AsyncStateMachine(typeof(<SendChangeRadioStation>d__8))]
	private void SendChangeRadioStation(RadioStationModel radioStationModel) { }

	public override void Update() { }

}

