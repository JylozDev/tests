namespace Models.Models.HelicopterTiltInput;

public class HelicopterTiltInputModel
{
	private readonly IPrimitiveData<Int32> _tiltAroundX; //Field offset: 0x10
	private readonly IPrimitiveData<Int32> _tiltAroundZ; //Field offset: 0x18
	private float _dataToInputModifier; //Field offset: 0x20
	private float _inputToDataModifier; //Field offset: 0x24

	public float TiltAroundX
	{
		 get { } //Length: 83
		 set { } //Length: 80
	}

	public float TiltAroundZ
	{
		 get { } //Length: 83
		 set { } //Length: 80
	}

	public HelicopterTiltInputModel(IPrimitiveData<Int32> tiltAroundX, IPrimitiveData<Int32> tiltAroundZ) { }

	public float get_TiltAroundX() { }

	public float get_TiltAroundZ() { }

	public void set_TiltAroundX(float value) { }

	public void set_TiltAroundZ(float value) { }

}

