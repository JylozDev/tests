//Type is in global namespace

[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
public class AkVertex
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

	public AkVertex() { }

	public AkVertex(float x, float y, float z) { }

	public void Clear() { }

	public void Clone(AkVertex other) { }

	public float get_X() { }

	public float get_Y() { }

	public float get_Z() { }

	public static int GetSizeOf() { }

	public static Vector3 op_Implicit(AkVertex vector) { }

	public void set_X(float value) { }

	public void set_Y(float value) { }

	public void set_Z(float value) { }

	public void Zero() { }

}

