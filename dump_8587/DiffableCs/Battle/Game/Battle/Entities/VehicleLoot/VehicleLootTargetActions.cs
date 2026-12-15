namespace Game.Battle.Entities.VehicleLoot;

public class VehicleLootTargetActions
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly VehicleLootEntityModel _entityModel; //Field offset: 0x30
	private readonly int _entityId; //Field offset: 0x38
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x40
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x48
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x50
	private readonly ObserverRequestModel _observerRequestModel; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ITargetAction <Open>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ITargetAction <Arrest>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ITargetAction <UnavailableRole>k__BackingField; //Field offset: 0x70

	public ITargetAction Arrest
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITargetAction Open
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITargetAction UnavailableRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleLootTargetActions(GlobalModel globalModel, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, VehicleLootEntityModel entityModel, BattleScreenContent battleScreenContent) { }

	private void ArrestAction() { }

	private bool CanOpenLoot() { }

	private bool CanTakeCargo() { }

	[CompilerGenerated]
	public ITargetAction get_Arrest() { }

	[CompilerGenerated]
	public ITargetAction get_Open() { }

	[CompilerGenerated]
	public ITargetAction get_UnavailableRole() { }

	private void OpenLoot() { }

	private void TakeCargo() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableOpenLootTrunk() { }

	private void UnavailableTakeCargoTrunk() { }

	private void UnavailableWithHighlightBecomeRobber() { }

}

