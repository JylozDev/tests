namespace Game.Battle.EntityModel.Loot;

public class LootTargetActions
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x20
	private readonly ILootModel _serverModel; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x40
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x48
	private readonly ObserverRequestModel _observerRequestModel; //Field offset: 0x50
	[CompilerGenerated]
	private readonly TargetAction <Loot>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly TargetAction <Arrest>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ITargetAction <UnavailableRoleTargetAction>k__BackingField; //Field offset: 0x68

	public TargetAction Arrest
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction Loot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITargetAction UnavailableRoleTargetAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootTargetActions(GlobalModel globalModel, BattleModel battleModel, ILootModel serverModel, BattleScreenContent battleScreenContent) { }

	private void ArrestLoot() { }

	[CompilerGenerated]
	public TargetAction get_Arrest() { }

	[CompilerGenerated]
	public TargetAction get_Loot() { }

	[CompilerGenerated]
	public ITargetAction get_UnavailableRoleTargetAction() { }

	private void OpenLoot() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableWithHighlightBecomeRobber() { }

}

