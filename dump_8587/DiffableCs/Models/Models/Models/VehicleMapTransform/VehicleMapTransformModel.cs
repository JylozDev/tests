namespace Models.Models.VehicleMapTransform;

public class VehicleMapTransformModel
{
	private readonly IPrimitiveData<Int32> _x; //Field offset: 0x10
	private readonly IPrimitiveData<Int32> _z; //Field offset: 0x18

	public int X
	{
		 get { } //Length: 70
	}

	public int Z
	{
		 get { } //Length: 70
	}

	public VehicleMapTransformModel(IPrimitiveData<Int32> x, IPrimitiveData<Int32> z) { }

	public int get_X() { }

	public int get_Z() { }

	public void Set(int x, int z) { }

	private void UpdateData(IPrimitiveData<Int32> data, int value) { }

}

