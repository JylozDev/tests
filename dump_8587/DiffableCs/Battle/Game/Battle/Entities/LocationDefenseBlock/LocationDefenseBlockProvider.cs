namespace Game.Battle.Entities.LocationDefenseBlock;

public class LocationDefenseBlockProvider : TargetActionsProvider
{
	private readonly LocationDefenseBlockActions _actions; //Field offset: 0x20
	private readonly BattleModel _battleModel; //Field offset: 0x28
	private readonly LocationDefenseBlockEntityModel _entityModel; //Field offset: 0x30
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private readonly LocalizedString _raidNoDecoderNotification; //Field offset: 0x48

	public LocationDefenseBlockProvider(LocationDefenseBlockActions actions, BattleModel battleModel, LocationDefenseBlockEntityModel entityModel, LocalizationKeys localizationKeys) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

