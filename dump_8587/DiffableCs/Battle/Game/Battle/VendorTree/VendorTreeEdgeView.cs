namespace Game.Battle.VendorTree;

public class VendorTreeEdgeView : VendorTreeBaseEdgeView
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"childTransform", "parentTransform", "hasData"})]
	private ValueTuple<RectTransform, RectTransform, Boolean> _rebuildData; //Field offset: 0x30

	public VendorTreeEdgeView() { }

	private void LateUpdate() { }

	public void UpdateEdge(RectTransform childTransform, RectTransform parentTransform) { }

}

