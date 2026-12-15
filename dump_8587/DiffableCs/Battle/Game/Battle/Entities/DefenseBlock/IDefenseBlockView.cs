namespace Game.Battle.Entities.DefenseBlock;

public interface IDefenseBlockView
{

	public Vector3 MarkerPosition
	{
		 get { } //Length: 0
	}

	public EnumStateElement<DefenseBlockState> Status
	{
		 get { } //Length: 0
	}

	public Transform ViewTransform
	{
		 get { } //Length: 0
	}

	public Vector3 get_MarkerPosition() { }

	public EnumStateElement<DefenseBlockState> get_Status() { }

	public Transform get_ViewTransform() { }

}

