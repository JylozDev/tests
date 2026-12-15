namespace Models.Models.SetPosition;

public class SetPositionModel : IPositionModel
{
	private const float _eps = 1E-08; //Field offset: 0x0
	private readonly IPrimitiveData<Single> _x; //Field offset: 0x10
	private readonly IPrimitiveData<Single> _y; //Field offset: 0x18
	private readonly IPrimitiveData<Single> _z; //Field offset: 0x20

	public override float X
	{
		 get { } //Length: 70
	}

	public override float Y
	{
		 get { } //Length: 70
	}

	public override float Z
	{
		 get { } //Length: 70
	}

	public SetPositionModel(IPrimitiveData<Single> x, IPrimitiveData<Single> y, IPrimitiveData<Single> z) { }

	public override float get_X() { }

	public override float get_Y() { }

	public override float get_Z() { }

	public void Set(float x, float y, float z) { }

}

