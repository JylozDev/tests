namespace Tripolygon.UModelerX.Runtime;

public class HotspotAxisRule : HotspotRule, IHotspotFilterRule
{
	internal enum HotspotAxis : int
	{
		TopOnly = 0,
		BottomOnly = 1,
		TopBottom = 2,
		SideOnly = 3,
		TopSide = 4,
		BottomSide = 5,
	}

	[SerializeField]
	public HotspotAxis AxisType; //Field offset: 0x20
	[SerializeField]
	public float LimitAngle; //Field offset: 0x24

	public HotspotAxisRule() { }

	public virtual HotspotRule Clone() { }

	public virtual void Copy(HotspotRule source) { }

	public virtual HotspotRule InitRule(UModelerXHotspot ActiveHotspot, HotspotLayout hotspotLayout) { }

	private override bool Tripolygon.UModelerX.Runtime.IHotspotFilterRule.Filtered(AABB aabb, Vector3[] planePos, Vector2[] planeUV, Int32[] outlineIndices, PlaneEx plane, ref Rotation allowRotation, ref float priorty) { }

	private override Rotation Tripolygon.UModelerX.Runtime.IHotspotFilterRule.GetRotation(PlaneEx plane) { }

}

