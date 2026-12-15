namespace Game.Battle.EntityModel.Loot;

public class HideObjectTargetActions
{
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x20
	private readonly LocationHideObjectDescription _hideObjectDescription; //Field offset: 0x28
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x30
	private bool _isRequesting; //Field offset: 0x38
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Action", "HideInside", "Search"})]
	private readonly ValueTuple<MultiTargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> <HideAndSearch>k__BackingField; //Field offset: 0x40

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Action", "HideInside", "Search"})]
	public ValueTuple<MultiTargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> HideAndSearch
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	public HideObjectTargetActions(PersonalNotificationModel personalNotificationModel, LocationHideObjectDescription hideObjectDescription, GlobalUISoundModel uiSoundModel, BattleModel battleModel, BattleScreenContent battleScreenContent) { }

	[CompilerGenerated]
	public ValueTuple<MultiTargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> get_HideAndSearch() { }

	private void Hide() { }

	private void SearchObject() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

