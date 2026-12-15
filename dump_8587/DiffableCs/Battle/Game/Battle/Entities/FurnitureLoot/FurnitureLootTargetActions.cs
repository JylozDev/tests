namespace Game.Battle.Entities.FurnitureLoot;

public class FurnitureLootTargetActions
{
	private readonly int _inventoryEntityId; //Field offset: 0x10
	private readonly ObserverRequestModel _observerRequestModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <OpenInventoryAction>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <TakeCargoAction>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly MultiTargetAction <MultiAction>k__BackingField; //Field offset: 0x48

	public MultiTargetAction MultiAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetActionWithNotificationItem OpenInventoryAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetActionWithNotificationItem TakeCargoAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FurnitureLootTargetActions(FurnitureLootModel furnitureModel, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent screenContent) { }

	[CompilerGenerated]
	public MultiTargetAction get_MultiAction() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_OpenInventoryAction() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_TakeCargoAction() { }

	private void OpenInventoryDialog() { }

	private void TakeCargo() { }

	private void UnavailableAction(LocalizedString localizedString, PersonalNotificationActionIds id = 0) { }

}

