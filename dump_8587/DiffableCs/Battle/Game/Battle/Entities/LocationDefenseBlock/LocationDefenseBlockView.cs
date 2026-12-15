namespace Game.Battle.Entities.LocationDefenseBlock;

public class LocationDefenseBlockView : MonoBehaviour, IDefenseBlockView
{
	[SerializeField]
	private Transform _marker; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<DefenseBlockState> <Status>k__BackingField; //Field offset: 0x28

	public override Vector3 MarkerPosition
	{
		 get { } //Length: 174
	}

	public private override EnumStateElement<DefenseBlockState> Status
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override Transform ViewTransform
	{
		 get { } //Length: 7
	}

	public LocationDefenseBlockView() { }

	public override Vector3 get_MarkerPosition() { }

	[CompilerGenerated]
	public override EnumStateElement<DefenseBlockState> get_Status() { }

	public override Transform get_ViewTransform() { }

	[CompilerGenerated]
	private void set_Status(EnumStateElement<DefenseBlockState> value) { }

}

