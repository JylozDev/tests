namespace Game.Battle.Entities.BuyerEntity;

public class BuyerTargetActions
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly BuyerPrivateEntityModel _buyerEntityModel; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TargetAction <Action>k__BackingField; //Field offset: 0x28

	public TargetAction Action
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuyerTargetActions(GlobalModel globalModel, BattleModel battleModel, BuyerPrivateEntityModel buyerEntityModel, BattleScreenContent battleScreenContent) { }

	[CompilerGenerated]
	public TargetAction get_Action() { }

	private void TriggerAction() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

