namespace Models.Models.TransformModel;

public class TransformModel : ITransformModel, IPositionModel, IRotationModel
{
	private const float _eps = 1E-08; //Field offset: 0x0
	private readonly IPrimitiveData<Single> _x; //Field offset: 0x10
	private readonly IPrimitiveData<Single> _y; //Field offset: 0x18
	private readonly IPrimitiveData<Single> _z; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _rx; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _ry; //Field offset: 0x30
	private readonly IPrimitiveData<Single> _rz; //Field offset: 0x38

	public override float Pitch
	{
		 get { } //Length: 70
		 set { } //Length: 20
	}

	public override float Roll
	{
		 get { } //Length: 70
		 set { } //Length: 20
	}

	public override float Rx
	{
		 get { } //Length: 70
		 set { } //Length: 20
	}

	public override float Ry
	{
		 get { } //Length: 70
		 set { } //Length: 20
	}

	public override float Rz
	{
		 get { } //Length: 70
		 set { } //Length: 20
	}

	public override float X
	{
		 get { } //Length: 70
	}

	public override float Y
	{
		 get { } //Length: 70
	}

	public override float Yaw
	{
		 get { } //Length: 70
		 set { } //Length: 20
	}

	public override float Z
	{
		 get { } //Length: 70
	}

	public TransformModel(IPrimitiveData<Single> x, IPrimitiveData<Single> y, IPrimitiveData<Single> z, IPrimitiveData<Single> rx, IPrimitiveData<Single> ry, IPrimitiveData<Single> rz) { }

	public override float get_Pitch() { }

	public override float get_Roll() { }

	public override float get_Rx() { }

	public override float get_Ry() { }

	public override float get_Rz() { }

	public override float get_X() { }

	public override float get_Y() { }

	public override float get_Yaw() { }

	public override float get_Z() { }

	private override void Models.Models.TransformModel.ITransformModel.SetPosition(in Vector3 position) { }

	public override void set_Pitch(float value) { }

	public override void set_Roll(float value) { }

	public void set_Rx(float value) { }

	public void set_Ry(float value) { }

	public void set_Rz(float value) { }

	public override void set_Yaw(float value) { }

	public override void SetPosition(float x, float y, float z) { }

	public void SetPosition(in Vector3 position) { }

	public virtual string ToString() { }

}

