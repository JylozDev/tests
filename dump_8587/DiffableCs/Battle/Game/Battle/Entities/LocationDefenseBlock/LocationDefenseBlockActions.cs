namespace Game.Battle.Entities.LocationDefenseBlock;

public class LocationDefenseBlockActions
{
	[CompilerGenerated]
	private readonly TargetAction <RepairAction>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly TargetAction <RaidAction>k__BackingField; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly BattleModel _battleModel; //Field offset: 0x28
	private readonly LocationDefenseBlockEntityModel _entityModel; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38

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

	public LocationDefenseBlockActions(GlobalModel globalModel, BattleModel battleModel, LocationDefenseBlockEntityModel entityModel, LocalizationKeys localizationKeys, TargetPriorityViewDescription targetPriorityViewDescription, UseHintViewDescription useHintViewDescription) { }

	[CompilerGenerated]
	public TargetAction get_RaidAction() { }

	[CompilerGenerated]
	public TargetAction get_RepairAction() { }

	private void OnRaidAction() { }

	private void OnRepairAction() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

