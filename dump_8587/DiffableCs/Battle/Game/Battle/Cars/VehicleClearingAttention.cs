namespace Game.Battle.Cars;

public static class VehicleClearingAttention
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public IInteractEntityModel interactEntityModel; //Field offset: 0x10
		public BattleCharacterModel battleCharacterModel; //Field offset: 0x18
		public Action onOkClickAction; //Field offset: 0x20
		public ModalDialogModel modalDialogModel; //Field offset: 0x28

		public <>c__DisplayClass14_0() { }

		internal bool <OpenDialog>b__0() { }

		internal void <OpenDialog>g__PrimaryButtonAction|1() { }

	}


	private static bool AllMemberPartyInThisLocation(PartyModel partyModel) { }

	private static bool CalculateTrunkModules(CarUpgradesSlotsModel upgradesSlotsModel, out int trunkCargoUpgradesCount, out int trunkInventoryUpgradesCount) { }

	public static bool CheckShowAttentionRemoveVehicle(GlobalModel globalModel, IPlotVehicleModel plotVehicleModel, PlayerBattleModel playerBattleModel, IBattleEntitiesModel battleEntitiesModel, InputActions inputActions, LocalizationKeys localizationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, IInteractEntityModel interactEntityModel) { }

	public static bool CheckShowAttentionReplaceVehicle(GlobalModel globalModel, IPlotVehicleModel plotVehicleModel, CarSlotDescription newCar, PlayerBattleModel playerBattleModel, IBattleEntitiesModel battleEntitiesModel, InputActions inputActions, LocalizationKeys localizationKeys, Text description, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, VehicleOwnersModel vehicleOwnersModel, IInteractEntityModel interactEntityModel) { }

	public static bool CheckShowAttentionReuseVehicle(GlobalModel globalModel, IPlotVehicleModel plotVehicleModel, PlayerBattleModel playerBattleModel, IBattleEntitiesModel battleEntitiesModel, InputActions inputActions, LocalizationKeys localizationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, VehicleOwnersModel vehicleOwnersModel, IInteractEntityModel interactEntityModel) { }

	private static bool HasAnyCarUpgrades(IPlotVehicleModel plotVehicleModel, PlayerBattleModel playerBattleModel) { }

	private static bool HasFallingUpgrades(IBattleEntitiesModel battleEntitiesModel, VehicleOwnersModel vehicleOwnersModel, IPlotVehicleModel plotVehicleModel, CarSlotDescription newCar) { }

	private static bool HasTrunkLoot(IPlotVehicleModel plotVehicleModel, PlayerBattleModel playerBattleModel) { }

	private static bool IsCarGaragesSpawned(PlotModel plotModel, Dictionary<Int32, PlotCarGarageModel> carGarages) { }

	private static bool IsPlotCarGaragesSpawned(int carGarageId, Dictionary<Int32, PlotCarGarageModel> carGarages) { }

	private static bool IsVehicleInsideBase(int vehicleId, PlotModel plotModel, WorldEntitiesModel worldEntitiesModel) { }

	public static bool IsVehicleInsideBase(int vehicleId, IPlotVehicleModel plotVehicleModel, WorldEntitiesModel worldEntitiesModel) { }

	private static bool IsVehicleInsideBase(PlayerEntityModel player, VehicleOwnersModel vehicleOwnersModel, IPlotVehicleModel plotVehicleModel, IBattleEntitiesModel battleEntitiesModel) { }

	private static bool IsVehicleInsideBase(PlotModel plotModel, BattleModel battleModel, PlayerEntityModel player) { }

	private static bool IsVehicleOnOtherLocation(GlobalModel globalModel, IPlotVehicleModel plotVehicleModel, PlayerEntityModel player) { }

	private static void OpenDialog(LocalizedString localizedHeader, Text localizedDescription, Action onOkClickAction, ModalDialogModel modalDialogModel, InputActions inputActions, BattleCharacterModel battleCharacterModel, IInteractEntityModel interactEntityModel, GlobalLocalizationKeys globalLocalizationKeys) { }

	public static void TryShowAttention(BattleCharacterModel serverModel, ModalDialogModel modalDialogModel, InputActions inputActions, NotificationKeys notificationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, IInteractEntityModel interactEntityModel, VehicleTypeDescription vehicleTypeDescription) { }

	public static bool TryShowAttentionByPartyVehicle(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, InputActions inputActions, NotificationKeys notificationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, IInteractEntityModel interactEntityModel, VehicleTypeDescription vehicleTypeDescription) { }

	public static bool TryShowAttentionByVehicle(GlobalModel globalModel, PlotModel plotModel, BattleModel battleModel, InputActions inputActions, NotificationKeys notificationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, IInteractEntityModel interactEntityModel, VehicleTypeDescription vehicleTypeDescription, bool despawnsRentedVehicle = true) { }

	public static bool TryShowAttentionForUnsetCarBench(GlobalModel globalModel, IPlotVehicleModel plotVehicleModel, IBattleEntitiesModel battleEntitiesModel, ModalDialogModel modalDialogModel, InputActions inputActions, LocalizationKeys localizationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, IInteractEntityModel interactEntityModel, bool isRemovePlotVehicle, VehicleOwnersModel vehicleOwnersModel) { }

	public static bool TryShowAttentionRemoveHelicopter(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, InputActions inputActions, NotificationKeys notificationKeys, GlobalLocalizationKeys globalLocalizationKeys, Action onOkClickAction, IInteractEntityModel interactEntityModel, VehicleTypeDescription vehicleTypeDescription) { }

}

