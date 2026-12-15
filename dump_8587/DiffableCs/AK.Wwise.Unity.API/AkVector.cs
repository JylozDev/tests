//Type is in global namespace

[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
public class AkVector
{
	private Vector3 Vector; //Field offset: 0x10

	public float X
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float Y
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float Z
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public AkVector() { }

	public float get_X() { }

	public float get_Y() { }

	public float get_Z() { }

	public static Vector3 op_Implicit(AkVector vector) { }

	public void set_X(float value) { }

	public void set_Y(float value) { }

	public void set_Z(float value) { }

	public void Zero() { }

}

