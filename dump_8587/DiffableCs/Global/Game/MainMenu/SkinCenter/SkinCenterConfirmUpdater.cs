namespace Game.MainMenu.SkinCenter;

public class SkinCenterConfirmUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <OnChangeCharacter>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterConfirmUpdater <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnChangeEmotionSkin>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterConfirmUpdater <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnChangeVehiclesSkins>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterConfirmUpdater <>4__this; //Field offset: 0x20
		private Enumerator<CarSlotDescription, TemporaryEnumValue<CarDescription>> <>7__wrap1; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x40
		private Enumerator<HelicopterSlotDescription, TemporaryEnumValue<HelicopterDescription>> <>7__wrap2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnChangeWeaponsSkins>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterConfirmUpdater <>4__this; //Field offset: 0x20
		private Enumerator<WeaponBaseDescription, TemporaryEnumValue<WeaponSkinDescription>> <>7__wrap1; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnConfirm>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterConfirmUpdater <>4__this; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendMessage>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterConfirmUpdater <>4__this; //Field offset: 0x20
		public IMessage message; //Field offset: 0x28
		public bool setCantConfirmed; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal enum ApplyToBattleMode : int
	{
		None = 0,
		OnlyBattle = 1,
		StartGame = 2,
	}

	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x20
	private readonly SkinsCheatStateModel _skinsCheatStateModel; //Field offset: 0x28
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x40
	private readonly List<Task> _changeTasks; //Field offset: 0x48
	private readonly Dictionary<EmotionSlotDescription, EmotionDescription> _emotionSlotsToSend; //Field offset: 0x50
	private readonly IRoomConnections _roomConnections; //Field offset: 0x58
	private readonly ApplyToBattleMode _applyToBattle; //Field offset: 0x60
	private readonly BattleConnectionModel _battleConnectionModel; //Field offset: 0x68
	private readonly IntroCinematicModel _introCinematicModel; //Field offset: 0x70

	public SkinCenterConfirmUpdater(GlobalModel globalModel, SkinCenterDialogModel dialogModel, IRoomConnections roomConnections, GlobalLocalizationKeys localizationKeys, SkinsCheatStateModel skinsCheatStateModel, SkinCenterModel skinCenterModel, ApplyToBattleMode applyToBattle) { }

	private static ValueTuple<CharacterBeardDescription, CharacterBodyDescription, CharacterHairDescription, CharacterHeadDescription, CharacterHairColorDescription, CharacterHairColorDescription, CharacterHairColorDescription, ValueTuple`8<CharacterHairColorDescription, CharacterHairColorDescription, CharacterSkinColorDescription, CharacterBagDescription, CharacterMaskDescription, CharacterEyeColorDescription, CharacterMarkDescription, ValueTuple`8<CharacterKeychainDescription, TattooDescription, CharacterFBodyDescription, CharacterFHairDescription, CharacterFHeadDescription, CharacterHairColorDescription, CharacterHairColorDescription, ValueTuple`8<CharacterHairColorDescription, CharacterSkinColorDescription, CharacterBagDescription, CharacterMaskDescription, CharacterEyeColorDescription, CharacterFMakeupDescription, CharacterFMakeupEyeColorDescription, ValueTuple`4<CharacterFMakeupLipColorDescription, CharacterFMarkDescription, CharacterKeychainDescription, TattooDescription>>>>> GetValidSkin(CharacterTemporaryModel model, SkinCenterModel skinCenterModel) { }

	[AsyncStateMachine(typeof(<OnChangeCharacter>d__17))]
	private Task OnChangeCharacter() { }

	[AsyncStateMachine(typeof(<OnChangeEmotionSkin>d__19))]
	private Task OnChangeEmotionSkin() { }

	[AsyncStateMachine(typeof(<OnChangeVehiclesSkins>d__21))]
	private Task OnChangeVehiclesSkins() { }

	[AsyncStateMachine(typeof(<OnChangeWeaponsSkins>d__22))]
	private Task OnChangeWeaponsSkins() { }

	[AsyncStateMachine(typeof(<OnConfirm>d__16))]
	private void OnConfirm() { }

	[AsyncStateMachine(typeof(<SendMessage>d__18))]
	private Task SendMessage(IMessage message, bool setCantConfirmed) { }

	public override void Update() { }

}

