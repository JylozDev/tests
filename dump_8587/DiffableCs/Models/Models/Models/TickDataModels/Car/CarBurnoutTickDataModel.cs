namespace Models.Models.TickDataModels.Car;

public class CarBurnoutTickDataModel
{
	public bool IsBurnout; //Field offset: 0x10
	public int RotationAxisWheelIndex; //Field offset: 0x14
	public int RotationAxisPairWheelIndex; //Field offset: 0x18

	public CarBurnoutTickDataModel() { }

}

