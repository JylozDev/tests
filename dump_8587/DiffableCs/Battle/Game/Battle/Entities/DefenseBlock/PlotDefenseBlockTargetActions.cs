namespace Game.Battle.Entities.DefenseBlock;

public class PlotDefenseBlockTargetActions
{
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly ObserverRequestModel _observerRequestModel; //Field offset: 0x20
	private readonly BattleInputModel _battleInput; //Field offset: 0x28
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x30
	private readonly int _privateDefenseBlockId; //Field offset: 0x38
	private readonly int _publicDefenseBlockId; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly TargetAction <ModifyAction>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <RaidAction>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TargetAction <RepairAction>k__BackingField; //Field offset: 0x50

	public TargetAction ModifyAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction RaidAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction RepairAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotDefenseBlockTargetActions(GlobalModel globalModel, LocalizationKeys localizationKeys, BattleScreenContent battleScreenContent, BattleModel battleModel, int privateDefenseBlockId, int publicDefenseBlockId) { }

	[CompilerGenerated]
	private void <OpenDefenseBlockModification>g__ShowDialog|18_0() { }

	[CompilerGenerated]
	private void <Raid>g__ShowDialog|19_0() { }

	[CompilerGenerated]
	private void <Repair>g__ShowDialog|20_0() { }

	[CompilerGenerated]
	public TargetAction get_ModifyAction() { }

	[CompilerGenerated]
	public TargetAction get_RaidAction() { }

	[CompilerGenerated]
	public TargetAction get_RepairAction() { }

	private void OpenDefenseBlockModification() { }

	private void Raid() { }

	private void Repair() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

