namespace Game.Global.Reputation;

public static class ReputationMessageRule
{
	[CompilerGenerated]
	private struct <UnlockAndSetAward>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public ImprisonmentAwardItemDescription awardItemDescription; //Field offset: 0x20
		public IImprisonmentYearsReadonlyModel claimedImprisonmentYearsModel; //Field offset: 0x28
		public IImprisonmentYearsReadonlyModel imprisonmentYearsModel; //Field offset: 0x30
		public PersonalNotificationModel personalNotificationModel; //Field offset: 0x38
		public GlobalLocalizationKeys globalLocalizationKeys; //Field offset: 0x40
		public IRoomConnection roomConnection; //Field offset: 0x48
		public LocationTattooUnlockDescription locationDescription; //Field offset: 0x50
		public GlobalUISoundModel uiSoundModel; //Field offset: 0x58
		public ICustomizationModel customization; //Field offset: 0x60
		public CharacterSexDescription sex; //Field offset: 0x68
		private int <awardSetIndex>5__2; //Field offset: 0x70
		private object <>u__1; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public static bool CanClaimImprisonmentAward(ImprisonmentAwardItemDescription awardItemDescription, int descriptionIndex, IImprisonmentYearsReadonlyModel claimedImprisonmentYearsModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel) { }

	[AsyncStateMachine(typeof(<UnlockAndSetAward>d__1))]
	public static Task<Boolean> UnlockAndSetAward(ImprisonmentAwardItemDescription awardItemDescription, LocationTattooUnlockDescription locationDescription, IImprisonmentYearsReadonlyModel claimedImprisonmentYearsModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, ICustomizationModel customization, CharacterSexDescription sex, GlobalUISoundModel uiSoundModel, PersonalNotificationModel personalNotificationModel, GlobalLocalizationKeys globalLocalizationKeys, IRoomConnection roomConnection) { }

}

