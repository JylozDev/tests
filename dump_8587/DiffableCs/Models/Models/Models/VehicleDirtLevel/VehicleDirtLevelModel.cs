namespace Models.Models.VehicleDirtLevel;

public class VehicleDirtLevelModel
{
	private readonly IPrimitiveData<Int32> _data; //Field offset: 0x10
	private readonly QuantizeModel _quantizeModel; //Field offset: 0x18
	private float _value; //Field offset: 0x20

	public float DequantizedValue
	{
		 get { } //Length: 101
	}

	public int QuantizedValue
	{
		 get { } //Length: 70
	}

	public float Value
	{
		 get { } //Length: 6
		 set { } //Length: 104
	}

	public VehicleDirtLevelModel(IPrimitiveData<Int32> data) { }

	public void Clear() { }

	public float get_DequantizedValue() { }

	public int get_QuantizedValue() { }

	public float get_Value() { }

	public void InitializeWithQuantizedValue(int value) { }

	public void set_Value(float value) { }

}

