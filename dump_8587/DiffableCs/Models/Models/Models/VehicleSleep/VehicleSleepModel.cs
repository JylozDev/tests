namespace Models.Models.VehicleSleep;

public class VehicleSleepModel
{
	private readonly IPrimitiveData<Int32> _sleepCounter; //Field offset: 0x10

	public int Counter
	{
		 get { } //Length: 70
		 set { } //Length: 71
	}

	public VehicleSleepModel(IPrimitiveData<Int32> sleepCounter) { }

	public int get_Counter() { }

	public void set_Counter(int value) { }

}

