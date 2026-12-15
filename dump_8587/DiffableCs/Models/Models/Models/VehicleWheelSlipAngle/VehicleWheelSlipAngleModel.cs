namespace Models.Models.VehicleWheelSlipAngle;

public class VehicleWheelSlipAngleModel
{
	private readonly IPrimitiveData<Int32> _valueData; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isSignPositiveData; //Field offset: 0x18
	private readonly QuantizeModel _quantizeModel; //Field offset: 0x20

	public int Sign
	{
		 get { } //Length: 88
		 set { } //Length: 75
	}

	public float Value
	{
		 get { } //Length: 89
	}

	public VehicleWheelSlipAngleModel(IPrimitiveData<Int32> valueData, IPrimitiveData<Boolean> isSignPositiveData) { }

	public void ConvertToDiscrete(float value, out float discreteValue, out int quantizedValue) { }

	public int get_Sign() { }

	public float get_Value() { }

	public void Set(int quantizedValue) { }

	public void set_Sign(int value) { }

}

