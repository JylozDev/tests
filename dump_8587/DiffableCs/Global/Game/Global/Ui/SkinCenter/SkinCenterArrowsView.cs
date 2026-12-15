namespace Game.Global.UI.SkinCenter;

public class SkinCenterArrowsView : SkinCenterContainerView
{
	internal enum PlacementState : int
	{
		Default = 0,
		Centered = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <ArrowRight>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <ArrowLeft>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<PlacementState> <Placement>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private StateGroup _state; //Field offset: 0x50
	[SerializeField]
	private GameObject[] _pages; //Field offset: 0x58
	private int _count; //Field offset: 0x60

	public private CompositeButtonView ArrowLeft
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView ArrowRight
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<PlacementState> Placement
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterArrowsView() { }

	[CompilerGenerated]
	public CompositeButtonView get_ArrowLeft() { }

	[CompilerGenerated]
	public CompositeButtonView get_ArrowRight() { }

	[CompilerGenerated]
	public EnumStateElement<PlacementState> get_Placement() { }

	[CompilerGenerated]
	private void set_ArrowLeft(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ArrowRight(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Placement(EnumStateElement<PlacementState> value) { }

	public void SetCount(int count) { }

	public void SetIndex(int index) { }

}

