namespace Game.Battle.Map;

public class AddMarkerPointerMapActionUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SetMessage>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public AddMarkerPointerMapActionUpdater <>4__this; //Field offset: 0x28
		public Vector3 point; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly MapDialogModel _mapDialogModel; //Field offset: 0x10
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x18
	private bool _isProgress; //Field offset: 0x20

	public AddMarkerPointerMapActionUpdater(MapDialogModel mapDialogModel, IRoomConnection roomConnectionsBattle) { }

	[AsyncStateMachine(typeof(<SetMessage>d__5))]
	private void SetMessage(Vector3 point) { }

	public override void Update() { }

}

