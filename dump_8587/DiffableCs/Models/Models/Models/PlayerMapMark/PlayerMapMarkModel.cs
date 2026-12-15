namespace Models.Models.PlayerMapMark;

public class PlayerMapMarkModel
{
	private readonly IPrimitiveData<Boolean> _hasMark; //Field offset: 0x10
	private readonly IPrimitiveData<Single> _x; //Field offset: 0x18
	private readonly IPrimitiveData<Single> _y; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _z; //Field offset: 0x28

	public bool HasMark
	{
		 get { } //Length: 70
	}

	public float X
	{
		 get { } //Length: 70
	}

	public float Y
	{
		 get { } //Length: 70
	}

	public float Z
	{
		 get { } //Length: 70
	}

	public PlayerMapMarkModel(IPrimitiveData<Boolean> hasMark, IPrimitiveData<Single> x, IPrimitiveData<Single> y, IPrimitiveData<Single> z) { }

	public bool get_HasMark() { }

	public float get_X() { }

	public float get_Y() { }

	public float get_Z() { }

	public void Set(float x, float y, float z) { }

	private void Set(bool hasMark, float x, float y, float z) { }

	public void Unset() { }

}

