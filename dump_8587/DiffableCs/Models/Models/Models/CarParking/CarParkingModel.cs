namespace Models.Models.CarParking;

public class CarParkingModel
{
	private readonly IPrimitiveData<Int64> _parkingOverTs; //Field offset: 0x10

	public long ParkingOverTs
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public CarParkingModel(IPrimitiveData<Int64> parkingOverTs) { }

	public long get_ParkingOverTs() { }

	public void set_ParkingOverTs(long value) { }

}

