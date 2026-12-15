namespace Game.Battle.EntityModel.Helicopter;

public class HelicopterTrunkTargetActions
{
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly ObserverRequestModel _observerRequestModel; //Field offset: 0x28
	private readonly HelicopterModel _helicopterModel; //Field offset: 0x30
	private readonly Event _dropSound; //Field offset: 0x38
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x40
	private readonly GameObject _trunkSoundEmitter; //Field offset: 0x48
	private readonly CarTrunkDistanceOpenModel _carTrunkDistanceOpenModel; //Field offset: 0x50
	private readonly PartyModel _partyModel; //Field offset: 0x58
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x60
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x68
	private readonly ICharacterSlotsModel _characterSlotsModel; //Field offset: 0x70
	private readonly IClanBattleCharacterTeamModel _clanBattleCharacterTeamModel; //Field offset: 0x78
	[CompilerGenerated]
	private readonly ITargetAction <Interact>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly TargetAction <Open>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly TargetAction <PutCargo>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly TargetAction <Refill>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly UnavailableTargetAction <UnavailableInteraction>k__BackingField; //Field offset: 0xA0

	public ITargetAction Interact
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction Open
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction PutCargo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction Refill
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UnavailableTargetAction UnavailableInteraction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HelicopterTrunkTargetActions(BattleModel battleModel, HelicopterModel helicopterModel, Event dropSound, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, TargetPriorityViewDescription targetPriorityViewDescription, IBattleEntitiesModel battleEntitiesModel, GameObject trunkSoundEmitter, LocalizationKeys localizationKeys, PartyModel partyModel) { }

	[CompilerGenerated]
	private void <.ctor>b__14_0() { }

	private bool CanOpenTrunk() { }

	private bool CanTakeCargo() { }

	[CompilerGenerated]
	public ITargetAction get_Interact() { }

	[CompilerGenerated]
	public TargetAction get_Open() { }

	[CompilerGenerated]
	public TargetAction get_PutCargo() { }

	[CompilerGenerated]
	public TargetAction get_Refill() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_UnavailableInteraction() { }

	public bool HasAccessToTrunk() { }

	private void OpenTrunk() { }

	private void PutCargoInTrunk() { }

	private void RefillAmmoWithCopCarTrunk() { }

	private void TakeCargo() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableOpenTrunk() { }

	private void UnavailableTakeCargoTrunk() { }

}

