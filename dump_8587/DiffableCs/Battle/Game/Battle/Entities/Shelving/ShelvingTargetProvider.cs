namespace Game.Battle.Entities.Shelving;

public class ShelvingTargetProvider : TargetProvider
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CargoInventorySlotModel, Boolean> <>9__18_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <GetPutCargoInvalidNotification>b__18_0(CargoInventorySlotModel slot) { }

	}

	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x20
	private readonly ShelvingModel _shelvingModel; //Field offset: 0x28
	private readonly ShelvingTargetActions _targetActions; //Field offset: 0x30
	private readonly BattleModel _battleModel; //Field offset: 0x38
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x48
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x50
	private readonly UnityRaycastTargetOptions _targetOptions; //Field offset: 0x58
	private readonly UnavailableTargetActionsKeys _unavailable; //Field offset: 0x60
	private readonly LocalizedString _breachUnavailableByItem; //Field offset: 0x68
	private readonly BreachEntityModel _breachEntity; //Field offset: 0x70
	private readonly int _modelEntityId; //Field offset: 0x78

	public ShelvingTargetProvider(BattleModel battleModel, ISettlementHelperModel settlementHelperModel, ShelvingModel shelvingModel, ShelvingTargetActions targetActions, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UnavailableTargetActionsKeys unavailableKeys, IPartyMemberAccessModel partyMemberAccessModel) { }

	private LocalizedString GetBreachInvalidNotification(BattleCharacterModel serverModel) { }

	private ITargetAction GetBreachOrOpenTargetAction(BattleCharacterModel serverModel) { }

	private LocalizedString GetIsKnockedNotification(BattleCharacterModel serverModel) { }

	private ITargetAction GetOpenAndRepairTargetAction(BattleCharacterModel serverModel) { }

	private ITargetAction GetOpenTargetAction(BattleCharacterModel serverModel) { }

	private LocalizedString GetPerformInvalidNotification(BattleCharacterModel serverModel) { }

	private LocalizedString GetPutCargoInvalidNotification(PlayerEntityModel player) { }

	private LocalizedString GetRepairInvalidNotification(BattleCharacterModel serverModel) { }

	private LocalizedString GetTakeCargoInvalidNotification() { }

	protected virtual ITargetAction GetTargetAction() { }

}

