namespace Models.Models.VehicleWheelSlipRatio;

public class VehicleWheelSlipRatioModel
{
	private readonly IPrimitiveData<Int32> _valueData; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isSignPositiveData; //Field offset: 0x18
	private readonly CarTireFrictionSettingsModel _settings; //Field offset: 0x20
	private readonly QuantizeModel _quantizeModel; //Field offset: 0x28
	private readonly float _min; //Field offset: 0x30

	public int Sign
	{
		 get { } //Length: 88
		 set { } //Length: 75
	}

	public float Value
	{
		 get { } //Length: 155
	}

	public VehicleWheelSlipRatioModel(IPrimitiveData<Int32> valueData, IPrimitiveData<Boolean> isSignPositiveData, CarTireFrictionSettingsModel settings) { }

	public void ConvertToDiscrete(float value, out float discreteValue, out int quantizedValue) { }

	private float Denormalize(float normalizedValue) { }

	public int get_Sign() { }

	public float get_Value() { }

	private float GetLength() { }

	private float Normalize(float value) { }

	public void Set(int quantizedValue) { }

	public void set_Sign(int value) { }

}

