namespace Game.Battle.EntityModel.StorageBox.Updaters;

public class StorageBoxTargetProvider : TargetProvider
{
	private readonly StorageBoxTargetActions _targetActions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly BattleModel _battleModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailable; //Field offset: 0x38
	private readonly BreachEntityModel _breachEntity; //Field offset: 0x40
	private readonly LocalizedString _breachUnavailableByItem; //Field offset: 0x48
	private readonly int _modelEntityId; //Field offset: 0x50

	public StorageBoxTargetProvider(StorageBoxModel storageBoxModel, StorageBoxTargetActions targetActions, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel) { }

	private LocalizedString GetBreachInvalidNotification() { }

	private LocalizedString GetOwnerOrPartyMemberOpenInvalidNotification() { }

	private ITargetAction GetPartyMemberOwnerTargetAction() { }

	private LocalizedString GetPerformInvalidNotification(BattleCharacterModel player) { }

	private LocalizedString GetRepairInvalidNotification() { }

	private ITargetAction GetSelfOwnerTargetAction() { }

	private ITargetAction GetStrangerTargetAction() { }

	protected virtual ITargetAction GetTargetAction() { }

}

