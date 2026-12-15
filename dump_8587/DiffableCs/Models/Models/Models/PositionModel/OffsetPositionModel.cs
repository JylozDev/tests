namespace Models.Models.PositionModel;

public class OffsetPositionModel : IPositionModel
{
	private readonly IPositionModel _positionModel; //Field offset: 0x10
	private readonly Vector3 _offset; //Field offset: 0x18

	public override float X
	{
		 get { } //Length: 76
	}

	public override float Y
	{
		 get { } //Length: 79
	}

	public override float Z
	{
		 get { } //Length: 79
	}

	public OffsetPositionModel(IPositionModel positionModel, Vector3 offset) { }

	public override float get_X() { }

	public override float get_Y() { }

	public override float get_Z() { }

}

