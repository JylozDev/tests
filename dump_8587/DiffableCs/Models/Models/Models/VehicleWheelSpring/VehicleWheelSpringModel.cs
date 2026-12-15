namespace Models.Models.VehicleWheelSpring;

public class VehicleWheelSpringModel
{
	private readonly IPrimitiveData<Int32> _data; //Field offset: 0x10
	private readonly VehicleSuspensionSettingsModel _settings; //Field offset: 0x18
	private readonly QuantizeModel _quantizeModel; //Field offset: 0x20

	public float Value
	{
		 get { } //Length: 103
	}

	public VehicleWheelSpringModel(IPrimitiveData<Int32> data, VehicleSuspensionSettingsModel settings) { }

	public void ConvertToDiscrete(float value, out float discreteValue, out int quantizedValue) { }

	private float Denormalize(float normalizedValue) { }

	public float get_Value() { }

	private float GetLength() { }

	private float Normalize(float value) { }

	public void Set(int quantizedValue) { }

}

