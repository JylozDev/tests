namespace Game.Battle.Entities.Plot.Builder;

public class PlotDefenseBlockView : MonoBehaviour, IDefenseBlockView
{
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[EnumInfo(typeof(DefenseBlockState))]
	[SerializeField]
	private EnumStateElement<DefenseBlockState> <Status>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private Vector3 _markerPosition; //Field offset: 0x30

	public override Vector3 MarkerPosition
	{
		 get { } //Length: 103
	}

	public private override EnumStateElement<DefenseBlockState> Status
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override Transform ViewTransform
	{
		 get { } //Length: 7
	}

	public PlotDefenseBlockView() { }

	public override Vector3 get_MarkerPosition() { }

	[CompilerGenerated]
	public override EnumStateElement<DefenseBlockState> get_Status() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	public override Transform get_ViewTransform() { }

	[CompilerGenerated]
	private void set_Status(EnumStateElement<DefenseBlockState> value) { }

	[CompilerGenerated]
	public void set_TargetObjectView(TargetObjectView value) { }

}

