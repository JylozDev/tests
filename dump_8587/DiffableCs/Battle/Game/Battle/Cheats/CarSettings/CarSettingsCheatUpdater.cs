namespace Game.Battle.Cheats.CarSettings;

public class CarSettingsCheatUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CarSettingsCheatTransmissionGear, CarTransmissionGearDescription> <>9__18_0; //Field offset: 0x8
		public static ItemWriteDelegate<EcuCarUpgradeDescription> <>9__31_0; //Field offset: 0x10
		public static ItemWriteDelegate<EngineCoolingCarUpgradeDescription> <>9__31_1; //Field offset: 0x18
		public static ItemWriteDelegate<SteeringRackCarUpgradeDescription> <>9__31_2; //Field offset: 0x20
		public static ItemWriteDelegate<SuspensionCarUpgradeDescription> <>9__31_3; //Field offset: 0x28
		public static ItemWriteDelegate<TurbochargerCarUpgradeDescription> <>9__31_4; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal CarTransmissionGearDescription <SetNewTransmissionSettings>b__18_0(CarSettingsCheatTransmissionGear viewGear) { }

		internal void <SetNewUpgradesSettings>b__31_0(IBinaryWriteStream stream, EcuCarUpgradeDescription key) { }

		internal void <SetNewUpgradesSettings>b__31_1(IBinaryWriteStream stream, EngineCoolingCarUpgradeDescription key) { }

		internal void <SetNewUpgradesSettings>b__31_2(IBinaryWriteStream stream, SteeringRackCarUpgradeDescription key) { }

		internal void <SetNewUpgradesSettings>b__31_3(IBinaryWriteStream stream, SuspensionCarUpgradeDescription key) { }

		internal void <SetNewUpgradesSettings>b__31_4(IBinaryWriteStream stream, TurbochargerCarUpgradeDescription key) { }

	}

	[CompilerGenerated]
	private sealed class <>c__32
	{
		public static readonly <>c__32<T> <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Value", "Index"})]
		public static Func<CarSettingsCheatUpgradesItem, Int32, ValueTuple`2<CarSettingsCheatUpgradesItem, Int32>> <>9__32_0; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Value", "Index"})]
		public static Func<ValueTuple`2<CarSettingsCheatUpgradesItem, Int32>, CarUpgradeEffectDescription> <>9__32_2; //Field offset: 0x0

		private static <>c__32`1() { }

		public <>c__32`1() { }

		internal ValueTuple<CarSettingsCheatUpgradesItem, Int32> <EncodeUpgradesCollection>b__32_0(CarSettingsCheatUpgradesItem upgrade, int index) { }

		internal CarUpgradeEffectDescription <EncodeUpgradesCollection>b__32_2(ValueTuple<CarSettingsCheatUpgradesItem, Int32> upgradeItem) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public ReadOnlyEnum<T> upgradesDescriptions; //Field offset: 0x0

		public <>c__DisplayClass32_0`1() { }

		internal T <EncodeUpgradesCollection>b__1(ValueTuple<CarSettingsCheatUpgradesItem, Int32> upgradeItem) { }

	}

	[CompilerGenerated]
	private struct <SendSetCarBurnoutSettingsOverrideMessage>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarSettingsCheatUpdater <>4__this; //Field offset: 0x28
		public CarDescription carDescription; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSetCarEngineSettingsOverrideMessage>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarSettingsCheatUpdater <>4__this; //Field offset: 0x28
		public CarDescription carDescription; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSetCarPhysicsDragSettingsOverrideMessage>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarSettingsCheatUpdater <>4__this; //Field offset: 0x28
		public CarDescription carDescription; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSetCarSteeringSettingsOverrideMessage>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarSettingsCheatUpdater <>4__this; //Field offset: 0x28
		public CarDescription carDescription; //Field offset: 0x30
		public Byte[] maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve; //Field offset: 0x38
		public Byte[] steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSetCarSuspensionSettingsOverrideMessage>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarSettingsCheatUpdater <>4__this; //Field offset: 0x28
		public CarDescription carDescription; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSetCarTireFrictionSettingsOverrideMessage>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarSettingsCheatUpdater <>4__this; //Field offset: 0x28
		public CarDescription carDescription; //Field offset: 0x30
		public Byte[] fwLongFrictionCurve; //Field offset: 0x38
		public Byte[] fwLatFrictionCurve; //Field offset: 0x40
		public Byte[] bwLongFrictionCurve; //Field offset: 0x48
		public Byte[] bwLatFrictionCurve; //Field offset: 0x50
		private object <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSetCarTransmissionSettingsOverrideMessage>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarSettingsCheatUpdater <>4__this; //Field offset: 0x28
		public CarDescription carDescription; //Field offset: 0x30
		public Byte[] forwardGears; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSetCarUpgradesSettingsOverrideMessage>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CarSettingsCheatUpdater <>4__this; //Field offset: 0x28
		public CarDescription carDescription; //Field offset: 0x30
		public Byte[] ecu; //Field offset: 0x38
		public Byte[] engineCooling; //Field offset: 0x40
		public Byte[] steeringRack; //Field offset: 0x48
		public Byte[] suspension; //Field offset: 0x50
		public Byte[] turbocharger; //Field offset: 0x58
		private object <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private enum InputCommand : int
	{
		Empty = 0,
		FillSuspensionWithReferences = 1,
		FillSuspensionWithOverride = 2,
		SetNewSuspensionSettings = 3,
		FillTireFrictionWithReferences = 4,
		FillTireFrictionWithOverride = 5,
		SetNewTireFrictionSettings = 6,
		FillSteeringWithReferences = 7,
		FillSteeringWithOverride = 8,
		SetNewSteeringSettings = 9,
		FillTransmissionWithReferences = 10,
		FillTransmissionWithOverride = 11,
		SetNewTransmissionSettings = 12,
		FillPhysicsDragWithReferences = 13,
		FillPhysicsDragWithOverride = 14,
		SetNewPhysicsDragSettings = 15,
		FillBurnoutWithReferences = 16,
		FillBurnoutWithOverride = 17,
		SetNewBurnoutSettings = 18,
		FillEngineWithReferences = 19,
		FillEngineWithOverride = 20,
		SetNewEngineSettings = 21,
		FillUpgradesWithReferences = 22,
		FillUpgradesWithOverride = 23,
		SetNewUpgradesSettings = 24,
	}

	private readonly CarSettingsCheatView _view; //Field offset: 0x10
	private readonly WorldSettingsOverrideModel _worldSettingsOverrideModel; //Field offset: 0x18
	private readonly IRoomConnection _roomConnection; //Field offset: 0x20

	public ReadOnlyEnum<CarDescription> CarDescriptionsEnum
	{
		 get { } //Length: 71
	}

	public CarSettingsCheatUpdater(CarSettingsCheatView view, WorldSettingsOverrideModel worldSettingsOverrideModel, IRoomConnection roomConnection) { }

	private Curve CalculateCurveFromAnimationCurve(AnimationCurve animationCurve) { }

	private void ClearAnimationCurve(AnimationCurve animationCurve) { }

	private void ClearInput() { }

	private static Byte[] EncodeUpgradesCollection(CarSettingsCheatUpgradesItem[] upgradesForEncode, ReadOnlyEnum<T> upgradesDescriptions, ItemWriteDelegate<T> writeKeyFunc) { }

	private void FillAnimationCurveWithCurve(AnimationCurve animationCurve, Curve curve) { }

	private void FillBurnoutWithOverride() { }

	private void FillBurnoutWithReferences() { }

	private void FillEngineWithOverride() { }

	private void FillEngineWithReferences() { }

	private void FillPhysicsDragWithOverride() { }

	private void FillPhysicsDragWithReferences() { }

	private void FillSteeringWithOverride() { }

	private void FillSteeringWithReferences() { }

	private void FillSuspensionWithOverride() { }

	private void FillSuspensionWithReferences() { }

	private void FillTireFrictionWithOverride() { }

	private void FillTireFrictionWithReferences() { }

	private void FillTransmissionWithOverride() { }

	private void FillTransmissionWithReferences() { }

	private static CarSettingsCheatUpgradesItem[] FillUpgradesCollection(IReadOnlyDictionary<T, CarUpgradeEffectDescription> collection) { }

	private void FillUpgradesWithOverride() { }

	private void FillUpgradesWithReferences() { }

	public ReadOnlyEnum<CarDescription> get_CarDescriptionsEnum() { }

	private InputCommand ReadInput() { }

	[AsyncStateMachine(typeof(<SendSetCarBurnoutSettingsOverrideMessage>d__38))]
	private void SendSetCarBurnoutSettingsOverrideMessage(CarDescription carDescription) { }

	[AsyncStateMachine(typeof(<SendSetCarEngineSettingsOverrideMessage>d__39))]
	private void SendSetCarEngineSettingsOverrideMessage(CarDescription carDescription) { }

	[AsyncStateMachine(typeof(<SendSetCarPhysicsDragSettingsOverrideMessage>d__37))]
	private void SendSetCarPhysicsDragSettingsOverrideMessage(CarDescription carDescription) { }

	[AsyncStateMachine(typeof(<SendSetCarSteeringSettingsOverrideMessage>d__35))]
	private void SendSetCarSteeringSettingsOverrideMessage(CarDescription carDescription, Byte[] maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve, Byte[] steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve) { }

	[AsyncStateMachine(typeof(<SendSetCarSuspensionSettingsOverrideMessage>d__33))]
	private void SendSetCarSuspensionSettingsOverrideMessage(CarDescription carDescription) { }

	[AsyncStateMachine(typeof(<SendSetCarTireFrictionSettingsOverrideMessage>d__34))]
	private void SendSetCarTireFrictionSettingsOverrideMessage(CarDescription carDescription, Byte[] fwLongFrictionCurve, Byte[] fwLatFrictionCurve, Byte[] bwLongFrictionCurve, Byte[] bwLatFrictionCurve) { }

	[AsyncStateMachine(typeof(<SendSetCarTransmissionSettingsOverrideMessage>d__36))]
	private void SendSetCarTransmissionSettingsOverrideMessage(CarDescription carDescription, Byte[] forwardGears) { }

	[AsyncStateMachine(typeof(<SendSetCarUpgradesSettingsOverrideMessage>d__40))]
	private void SendSetCarUpgradesSettingsOverrideMessage(CarDescription carDescription, Byte[] ecu, Byte[] engineCooling, Byte[] steeringRack, Byte[] suspension, Byte[] turbocharger) { }

	private void SetNewBurnoutSettings() { }

	private void SetNewEngineSettings() { }

	private void SetNewPhysicsDragSettings() { }

	private void SetNewSteeringSettings() { }

	private void SetNewSuspensionSettings() { }

	private void SetNewTireFrictionSettings() { }

	private void SetNewTransmissionSettings() { }

	private void SetNewUpgradesSettings() { }

	public override void Update() { }

}

