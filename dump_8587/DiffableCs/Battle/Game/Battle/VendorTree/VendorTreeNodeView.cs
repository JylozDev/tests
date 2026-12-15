namespace Game.Battle.VendorTree;

public class VendorTreeNodeView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private LayoutGroupElement <LayoutGroupElement>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LayoutGroupElement <ChildrenLayoutGroupElement>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private VendorTreeItemView <ItemView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <ChildrenContainer>k__BackingField; //Field offset: 0x38
	private RectTransform _rectTransform; //Field offset: 0x40

	public private RectTransform ChildrenContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LayoutGroupElement ChildrenLayoutGroupElement
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private VendorTreeItemView ItemView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LayoutGroupElement LayoutGroupElement
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RectTransform RectTransform
	{
		 get { } //Length: 181
	}

	public VendorTreeNodeView() { }

	[CompilerGenerated]
	public RectTransform get_ChildrenContainer() { }

	[CompilerGenerated]
	public LayoutGroupElement get_ChildrenLayoutGroupElement() { }

	[CompilerGenerated]
	public VendorTreeItemView get_ItemView() { }

	[CompilerGenerated]
	public LayoutGroupElement get_LayoutGroupElement() { }

	public RectTransform get_RectTransform() { }

	[CompilerGenerated]
	private void set_ChildrenContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_ChildrenLayoutGroupElement(LayoutGroupElement value) { }

	[CompilerGenerated]
	private void set_ItemView(VendorTreeItemView value) { }

	[CompilerGenerated]
	private void set_LayoutGroupElement(LayoutGroupElement value) { }

	public void UpdateNode(Vector2 halfDistanceBetweenNodes, VendorTreeQuadrant quadrant, Vector2Int selfSlide, Vector2Int childrenSlide) { }

}

