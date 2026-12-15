namespace Models.Models.HelicopterWheels;

[DefaultMember("Item")]
public class HelicopterWheelsModel : IEnumerable<HelicopterWheelModel>, IEnumerable
{
	private readonly List<HelicopterWheelModel> _wheels; //Field offset: 0x10

	public HelicopterWheelModel BlWheel
	{
		 get { } //Length: 73
	}

	public HelicopterWheelModel BrWheel
	{
		 get { } //Length: 73
	}

	public int Count
	{
		 get { } //Length: 60
	}

	public HelicopterWheelModel FlWheel
	{
		 get { } //Length: 70
	}

	public HelicopterWheelModel FrWheel
	{
		 get { } //Length: 73
	}

	public HelicopterWheelModel Item
	{
		 get { } //Length: 81
	}

	public HelicopterWheelsModel(HelicopterData data, HelicopterDescription helicopterDescription, VehicleSuspensionSettingsModel settings) { }

	public HelicopterWheelModel get_BlWheel() { }

	public HelicopterWheelModel get_BrWheel() { }

	public int get_Count() { }

	public HelicopterWheelModel get_FlWheel() { }

	public HelicopterWheelModel get_FrWheel() { }

	public HelicopterWheelModel get_Item(int index) { }

	public override IEnumerator<HelicopterWheelModel> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

