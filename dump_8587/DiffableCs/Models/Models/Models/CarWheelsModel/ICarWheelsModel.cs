namespace Models.Models.CarWheelsModel;

[DefaultMember("Item")]
public interface ICarWheelsModel : IEnumerable<ICarWheelModel>, IEnumerable
{

	public ICarWheelModel BlWheel
	{
		 get { } //Length: 0
	}

	public ICarWheelModel BrWheel
	{
		 get { } //Length: 0
	}

	public int Count
	{
		 get { } //Length: 0
	}

	public ICarWheelModel FlWheel
	{
		 get { } //Length: 0
	}

	public ICarWheelModel FrWheel
	{
		 get { } //Length: 0
	}

	public ICarWheelModel Item
	{
		 get { } //Length: 0
	}

	public ICarWheelModel get_BlWheel() { }

	public ICarWheelModel get_BrWheel() { }

	public int get_Count() { }

	public ICarWheelModel get_FlWheel() { }

	public ICarWheelModel get_FrWheel() { }

	public ICarWheelModel get_Item(int index) { }

}

