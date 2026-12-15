namespace Game.Battle.Map;

internal class ClickPointerMapActionUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SetMarker>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public MapPoint mapPoint; //Field offset: 0x28
		public ClickPointerMapActionUpdater <>4__this; //Field offset: 0x30
		private MapBuildingPoint <mapBuildingPoint>5__2; //Field offset: 0x38
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetMessage>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public ClickPointerMapActionUpdater <>4__this; //Field offset: 0x20
		public Vector3 point; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnsetMarker>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClickPointerMapActionUpdater <>4__this; //Field offset: 0x28
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnsetMessage>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public ClickPointerMapActionUpdater <>4__this; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _clickDelay = 0,2; //Field offset: 0x0
	private readonly MapView _mapView; //Field offset: 0x10
	private readonly PointerButtonView _pointerButtonView; //Field offset: 0x18
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x20
	private readonly MapDialogModel _mapDialogModel; //Field offset: 0x28
	private readonly BattleUISoundModel _uiSoundModel; //Field offset: 0x30
	private readonly MapSizeModel _mapSizeModel; //Field offset: 0x38
	private readonly MapAreaCalculate _mapAreaCalculate; //Field offset: 0x40
	private readonly CharacterControlActions _actions; //Field offset: 0x48
	private readonly bool _isKeyboardMouseInput; //Field offset: 0x50
	private IBuildingMapMarkerModel _previousBuilding; //Field offset: 0x58
	private bool _isProgress; //Field offset: 0x60
	private float _lastClickTime; //Field offset: 0x64

	public ClickPointerMapActionUpdater(MapDialogView mapDialogView, BattleModel battleModel, IRoomConnection roomConnectionsBattle, BattleUISoundModel uiSoundModel, MapSizeModel mapSizeModel, MapAreaCalculate mapAreaCalculate, CharacterControlActions actions, bool isKeyboardMouseInput) { }

	private MapPoint GetMapPoint(Vector2 screenPosition) { }

	private MapPoint GetMapTerrainPoint(Vector2 screenPosition) { }

	private Vector2 GetPointPosition(Vector2 screenPosition) { }

	private void HideBuildingInfoPanel() { }

	private void SetCustomMarker(MapPoint mapPoint) { }

	[AsyncStateMachine(typeof(<SetMarker>d__18))]
	private void SetMarker(MapPoint mapPoint) { }

	[AsyncStateMachine(typeof(<SetMessage>d__24))]
	private Task<Boolean> SetMessage(Vector3 point) { }

	private void ShowInfoPanel(IMapMarkerModel showInfoMapMarkerModel) { }

	[AsyncStateMachine(typeof(<UnsetMarker>d__17))]
	private void UnsetMarker() { }

	[AsyncStateMachine(typeof(<UnsetMessage>d__23))]
	private Task<Boolean> UnsetMessage() { }

	public override void Update() { }

}

