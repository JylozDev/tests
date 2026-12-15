namespace Game.Battle.Cheats.HelicopterSettings;

public class HelicopterSettingsCheatUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendSetHelicopterChassisSettingsOverrideMessage>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public HelicopterSettingsCheatUpdater <>4__this; //Field offset: 0x28
		public HelicopterDescription helicopterDescription; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSetHelicopterEngineSettingsOverrideMessage>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public HelicopterSettingsCheatUpdater <>4__this; //Field offset: 0x28
		public HelicopterDescription helicopterDescription; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSetHelicopterHandlingSettingsOverrideMessage>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public HelicopterSettingsCheatUpdater <>4__this; //Field offset: 0x28
		public HelicopterDescription helicopterDescription; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSetHelicopterSuspensionSettingsOverrideMessage>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public HelicopterSettingsCheatUpdater <>4__this; //Field offset: 0x28
		public HelicopterDescription helicopterDescription; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private enum InputCommand : int
	{
		Empty = 0,
		FillHandlingWithReferences = 1,
		FillHandlingWithOverride = 2,
		SetNewHandlingSettings = 3,
		FillSuspensionWithReferences = 4,
		FillSuspensionWithOverride = 5,
		SetNewSuspensionSettings = 6,
		FillChassisWithReferences = 7,
		FillChassisWithOverride = 8,
		SetNewChassisSettings = 9,
		FillEngineWithReferences = 10,
		FillEngineWithOverride = 11,
		SetNewEngineSettings = 12,
	}

	private readonly HelicopterSettingsCheatView _view; //Field offset: 0x10
	private readonly WorldSettingsOverrideModel _worldSettingsOverrideModel; //Field offset: 0x18
	private readonly IRoomConnection _roomConnection; //Field offset: 0x20

	private ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionsEnum
	{
		private get { } //Length: 71
	}

	public HelicopterSettingsCheatUpdater(HelicopterSettingsCheatView view, WorldSettingsOverrideModel worldSettingsOverrideModel, IRoomConnection roomConnection) { }

	private void ClearInput() { }

	private void FillChassisWithOverride() { }

	private void FillChassisWithReferences() { }

	private void FillEngineWithOverride() { }

	private void FillEngineWithReferences() { }

	private void FillHandlingWithOverride() { }

	private void FillHandlingWithReferences() { }

	private void FillSuspensionWithOverride() { }

	private void FillSuspensionWithReferences() { }

	private ReadOnlyEnum<HelicopterDescription> get_HelicopterDescriptionsEnum() { }

	private InputCommand ReadInput() { }

	[AsyncStateMachine(typeof(<SendSetHelicopterChassisSettingsOverrideMessage>d__21))]
	private void SendSetHelicopterChassisSettingsOverrideMessage(HelicopterDescription helicopterDescription) { }

	[AsyncStateMachine(typeof(<SendSetHelicopterEngineSettingsOverrideMessage>d__22))]
	private void SendSetHelicopterEngineSettingsOverrideMessage(HelicopterDescription helicopterDescription) { }

	[AsyncStateMachine(typeof(<SendSetHelicopterHandlingSettingsOverrideMessage>d__19))]
	private void SendSetHelicopterHandlingSettingsOverrideMessage(HelicopterDescription helicopterDescription) { }

	[AsyncStateMachine(typeof(<SendSetHelicopterSuspensionSettingsOverrideMessage>d__20))]
	private void SendSetHelicopterSuspensionSettingsOverrideMessage(HelicopterDescription helicopterDescription) { }

	private void SetNewChassisSettings() { }

	private void SetNewEngineSettings() { }

	private void SetNewHandlingSettings() { }

	private void SetNewSuspensionSettings() { }

	public override void Update() { }

}

