namespace Tripolygon.UModelerX.Runtime;

public class HotspotUVDirectRule : HotspotRule, IHotspotFilterRule
{
	private static float angleTestMin; //Field offset: 0x0
	private static float angleTestCenter; //Field offset: 0x4
	private static float angleTestMax; //Field offset: 0x8
	[SerializeField]
	public bool XPlus; //Field offset: 0x20
	[SerializeField]
	public bool XMinus; //Field offset: 0x21
	[SerializeField]
	public bool YPlus; //Field offset: 0x22
	[SerializeField]
	public bool YMinus; //Field offset: 0x23
	[SerializeField]
	public bool ZPlus; //Field offset: 0x24
	[SerializeField]
	public bool ZMinus; //Field offset: 0x25

	private static HotspotUVDirectRule() { }

	public HotspotUVDirectRule() { }

	private static bool AngleTest(float angle) { }

	public virtual HotspotRule Clone() { }

	public virtual void Copy(HotspotRule source) { }

	public override Rotation GetRotation(PlaneEx plane) { }

	private override bool Tripolygon.UModelerX.Runtime.IHotspotFilterRule.Filtered(AABB aabb, Vector3[] planePos, Vector2[] planeUV, Int32[] outlineIndices, PlaneEx plane, ref Rotation allowRotation, ref float priorty) { }

}

