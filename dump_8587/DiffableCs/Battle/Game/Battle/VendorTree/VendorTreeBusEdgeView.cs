namespace Game.Battle.VendorTree;

public class VendorTreeBusEdgeView : VendorTreeBaseEdgeView
{
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <Bar>k__BackingField; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"parentPort", "leftChildPort", "rightChildPort", "isTop", "hasData"})]
	private ValueTuple<RectTransform, RectTransform, RectTransform, Boolean, Boolean> _rebuildData; //Field offset: 0x38

	private RectTransform Bar
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public VendorTreeBusEdgeView() { }

	[CompilerGenerated]
	private RectTransform get_Bar() { }

	private void LateUpdate() { }

	[CompilerGenerated]
	private void set_Bar(RectTransform value) { }

	public void UpdateBus(RectTransform parentPort, RectTransform leftChildPort, RectTransform rightChildPort, bool isTop) { }

}

