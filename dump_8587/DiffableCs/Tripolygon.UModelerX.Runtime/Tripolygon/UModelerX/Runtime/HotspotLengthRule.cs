namespace Tripolygon.UModelerX.Runtime;

public class HotspotLengthRule : HotspotRule, IHotspotFilterRule
{
	[SerializeField]
	public bool IsEnableMinU; //Field offset: 0x20
	[SerializeField]
	public float MinU; //Field offset: 0x24
	[SerializeField]
	public bool IsEnableMinV; //Field offset: 0x28
	[SerializeField]
	public float MinV; //Field offset: 0x2C
	[SerializeField]
	public bool IsEnableMaxU; //Field offset: 0x30
	[SerializeField]
	public float MaxU; //Field offset: 0x34
	[SerializeField]
	public bool IsEnableMaxV; //Field offset: 0x38
	[SerializeField]
	public float MaxV; //Field offset: 0x3C

	public HotspotLengthRule() { }

	public virtual HotspotRule Clone() { }

	public virtual void Copy(HotspotRule source) { }

	public static bool FilterRule(Vector2 uvAABBSize, AABB lengthRule, ref Rotation allowRotation, ref float priorty) { }

	public static float GabPriority(Vector2 aabbSize, AABB lengthRule) { }

	public virtual HotspotRule InitRule(UModelerXHotspot ActiveHotspot, HotspotLayout hotspotLayout) { }

	private override bool Tripolygon.UModelerX.Runtime.IHotspotFilterRule.Filtered(AABB aabb, Vector3[] planePos, Vector2[] planeUV, Int32[] outlineIndices, PlaneEx plane, ref Rotation allowRotation, ref float priorty) { }

	private override Rotation Tripolygon.UModelerX.Runtime.IHotspotFilterRule.GetRotation(PlaneEx plane) { }

}

