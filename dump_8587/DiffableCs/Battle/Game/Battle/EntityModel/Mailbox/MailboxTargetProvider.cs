namespace Game.Battle.EntityModel.Mailbox;

public class MailboxTargetProvider : TargetActionsProvider
{
	private readonly MailboxTargetActions _targetActions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30

	public MailboxTargetProvider(MailboxTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

