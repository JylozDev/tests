namespace Game.Battle.EntityModel.FirstAidCabinet;

public class FirstAidCabinetTargetActions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public FirstAidCabinetTargetActions <>4__this; //Field offset: 0x10
		public LocalizedString term; //Field offset: 0x18
		public PersonalNotificationActionIds id; //Field offset: 0x20

		public <>c__DisplayClass8_0() { }

		internal void <InvalidNotification>g__ShowNotification|0() { }

	}

	private readonly FirstAidCabinetModel _firstAidCabinetModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x20
	private readonly PersonalNotificationModel _notification; //Field offset: 0x28
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TargetAction <Heal>k__BackingField; //Field offset: 0x38

	public TargetAction Heal
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FirstAidCabinetTargetActions(GlobalModel globalModel, FirstAidCabinetModel firstAidCabinetModel, BattleInputModel battleInputModel, ClientCodexModel clientCodexModel, BattleScreenContent battleScreenContent) { }

	[CompilerGenerated]
	public TargetAction get_Heal() { }

	private void InvalidNotification(LocalizedString term, PersonalNotificationActionIds id) { }

	private void OnHeal() { }

	private void StartHeal() { }

}

