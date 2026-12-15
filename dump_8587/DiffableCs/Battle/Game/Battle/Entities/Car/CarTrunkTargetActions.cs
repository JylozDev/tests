namespace Game.Battle.Entities.Car;

public class CarTrunkTargetActions
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly BreachStateEntityModel _breachStateEntityModel; //Field offset: 0x18
	private readonly CarInventoryModel _carInventoryModel; //Field offset: 0x20
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly ObserverRequestModel _observerRequestModel; //Field offset: 0x48
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x50
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x58
	private readonly GameObject _trunkSoundEmitter; //Field offset: 0x60
	private readonly CarTrunkDistanceOpenModel _carTrunkDistanceOpenModel; //Field offset: 0x68
	private readonly PartyModel _partyModel; //Field offset: 0x70
	private readonly ClanModel _clanModel; //Field offset: 0x78
	private readonly INow _now; //Field offset: 0x80
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x88
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x90
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x98
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0xA0
	private readonly BreachEntityModel _breachEntity; //Field offset: 0xA8
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0xB0
	private readonly BattleModeDescription _battleMode; //Field offset: 0xB8
	private readonly ICharacterSlotsModel _characterSlotsModel; //Field offset: 0xC0
	private readonly IClanBattleCharacterTeamModel _clanBattleCharacterTeamModel; //Field offset: 0xC8
	private readonly DeferredOpenModel _deferredOpenModel; //Field offset: 0xD0
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0xD8
	private readonly CarUpgradesHolderOpenModel _carUpgradesHolderOpenModel; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly ITargetAction <Interact>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly ITargetAction <RepairInteract>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly TargetAction <CopRepair>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly ITargetAction <BurglarInteract>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly TargetAction <Refill>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly TargetAction <PutCargo>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly TargetAction <Open>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly TargetAction <Breach>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly UnavailableTargetAction <UnavailableBreach>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly UnavailableTargetAction <UnavailableBreachCitizen>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly UnavailableTargetAction <UnavailableInteraction>k__BackingField; //Field offset: 0x138

	public TargetAction Breach
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ITargetAction BurglarInteract
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction CopRepair
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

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

	public ITargetAction RepairInteract
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UnavailableTargetAction UnavailableBreach
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UnavailableTargetAction UnavailableBreachCitizen
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UnavailableTargetAction UnavailableInteraction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarTrunkTargetActions(GlobalModel globalModel, BattleModel battleModel, BreachStateEntityModel breachStateEntityModel, CarInventoryModel carInventoryModel, BattleScreenContent battleScreenContent, IBattleEntitiesModel battleEntitiesModel, GameObject trunkSoundEmitter, INow now) { }

	[CompilerGenerated]
	private void <OpenTrunk>g__OpenDialog|39_0() { }

	private void BreachTrunk() { }

	private bool CanManage() { }

	private bool CanOpenTrunk() { }

	private bool CanOpenUpgrades(VehicleTrunkInventorySettingsDescription trunkInventorySettingsDescription, CarInventoryModel carInventoryModel) { }

	private bool CanRepairTrunk() { }

	private bool CanTakeCargo() { }

	[CompilerGenerated]
	public TargetAction get_Breach() { }

	[CompilerGenerated]
	public ITargetAction get_BurglarInteract() { }

	[CompilerGenerated]
	public TargetAction get_CopRepair() { }

	[CompilerGenerated]
	public ITargetAction get_Interact() { }

	[CompilerGenerated]
	public TargetAction get_Open() { }

	[CompilerGenerated]
	public TargetAction get_PutCargo() { }

	[CompilerGenerated]
	public TargetAction get_Refill() { }

	[CompilerGenerated]
	public ITargetAction get_RepairInteract() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_UnavailableBreach() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_UnavailableBreachCitizen() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_UnavailableInteraction() { }

	public bool HasAccessToTrunk() { }

	public bool IsOwnerTrunk() { }

	private void OpenTrunk() { }

	private void OpenUpgrades() { }

	private void PutCargoInTrunk() { }

	private void RefillAmmoWithCopCarTrunk() { }

	private void RepairTrunk() { }

	private void TakeCargo() { }

	private bool TryGetInvalidOpenInventoryNotification(out LocalizedString invalidNotification) { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableBreachTrunk() { }

	private void UnavailableBreachTrunkCitizen() { }

	private void UnavailableInteractionTrunk() { }

	private void UnavailableOpenTrunk() { }

	private void UnavailableRepairTrunk() { }

	private void UnavailableTakeCargoTrunk() { }

	private void UnavailableToManage() { }

}

