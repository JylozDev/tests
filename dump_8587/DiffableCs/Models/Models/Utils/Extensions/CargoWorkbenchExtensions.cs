namespace Models.Utils.Extensions;

public static class CargoWorkbenchExtensions
{

	public static CargoWorkbenchDescription BuildDescriptionByItem(InventoryItemDescription item) { }

	public static CargoWorkbenchDescription BuildDescriptionBySlotValue(PlotBuildingCargoWorkbenchSlotDescription slotDescription, CargoWorkbenchesModel<CargoOpenWorkbenchModel> openWorkbenches, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> exchangeWorkbenches) { }

	public static bool IsCompatible(CargoWorkbenchDescription description, CargoWorkbenchTypeDescription slotType) { }

	public static bool IsSlotEmpty(PlotBuildingCargoWorkbenchSlotDescription slotDescription, CargoWorkbenchesModel<CargoOpenWorkbenchModel> openWorkbenches, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> exchangeWorkbenches) { }

}

