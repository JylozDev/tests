namespace Game.Battle.Entities.Car;

public class CarUndercarriageTargetActions : ICarUpgradesHolderTargetActions
{
	private readonly int _vehicleId; //Field offset: 0x10
	private readonly CarUpgradesHolderOpenModel _carUpgradesHolderOpenModel; //Field offset: 0x18
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x20
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <Open>k__BackingField; //Field offset: 0x48

	public override TargetAction Open
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarUndercarriageTargetActions(IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, BattleModel battleModel, GlobalModel globalModel, int vehicleId) { }

	[CompilerGenerated]
	public override TargetAction get_Open() { }

	public override bool HasAccess() { }

	private void OpenUnderCarriage() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

