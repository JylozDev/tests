namespace Models.Models.CarWheelsModel;

[DefaultMember("Item")]
public class CarWheelsModel : ICarWheelsModel, IEnumerable<ICarWheelModel>, IEnumerable
{
	private readonly List<ICarWheelModel> _wheels; //Field offset: 0x10

	public override ICarWheelModel BlWheel
	{
		 get { } //Length: 73
	}

	public override ICarWheelModel BrWheel
	{
		 get { } //Length: 73
	}

	public override int Count
	{
		 get { } //Length: 60
	}

	public override ICarWheelModel FlWheel
	{
		 get { } //Length: 70
	}

	public override ICarWheelModel FrWheel
	{
		 get { } //Length: 73
	}

	public override ICarWheelModel Item
	{
		 get { } //Length: 81
	}

	public CarWheelsModel(CarData data, CarDescription carDescription, VehicleSuspensionSettingsModel suspensionSettingsModel, CarTireFrictionSettingsModel frictionSettingsModel) { }

	public override ICarWheelModel get_BlWheel() { }

	public override ICarWheelModel get_BrWheel() { }

	public override int get_Count() { }

	public override ICarWheelModel get_FlWheel() { }

	public override ICarWheelModel get_FrWheel() { }

	public override ICarWheelModel get_Item(int index) { }

	public override IEnumerator<ICarWheelModel> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

