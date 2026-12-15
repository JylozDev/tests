namespace Models.Models.HelicopterThrustInput;

public class HelicopterThrustInputModel
{
	private readonly IPrimitiveData<Int32> _data; //Field offset: 0x10
	private float _dataToInputModifier; //Field offset: 0x18
	private float _inputToDataModifier; //Field offset: 0x1C

	public float Value
	{
		 get { } //Length: 83
		 set { } //Length: 80
	}

	public HelicopterThrustInputModel(IPrimitiveData<Int32> data) { }

	public float get_Value() { }

	public void set_Value(float value) { }

}

