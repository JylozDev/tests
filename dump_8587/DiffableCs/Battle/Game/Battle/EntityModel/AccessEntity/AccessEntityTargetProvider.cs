namespace Game.Battle.EntityModel.AccessEntity;

public class AccessEntityTargetProvider : TargetActionsProvider
{
	private readonly AccessEntityTargetActions _actions; //Field offset: 0x20
	private readonly AccessEntityModel _model; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38
	private readonly ComputedLocationDescription _location; //Field offset: 0x40
	private readonly Dictionary<Int32, StaticLootObjectModel> _staticLootObjects; //Field offset: 0x48
	private readonly Text<LocalizedString> _needAccessItemNotification; //Field offset: 0x50

	public AccessEntityTargetProvider(AccessEntityTargetActions actions, AccessEntityModel model, BattleModel battleModel, UnavailableTargetActionsKeys unavailableKeys, InventoryItemViewDescriptions itemViewDescriptions) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

