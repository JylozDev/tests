namespace Game.Battle.Entities.Car.Models;

[Extension]
public static class CarInventoryExtension
{

	[Extension]
	public static CarInventoryModel ToCarInventoryModel(CarModel carModel) { }

	[Extension]
	public static CarInventoryModel ToCarInventoryModel(IPlotCarModel carModel) { }

}

