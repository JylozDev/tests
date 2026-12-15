namespace Tripolygon.UModelerX.Runtime;

public class HotspotLayout
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public Type hotspotRuleType; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal bool <GetRule>b__0(HotspotRule a) { }

	}

	[SerializeField]
	public int LayoutIndex; //Field offset: 0x10
	[SerializeField]
	public string LayoutName; //Field offset: 0x18
	[SerializeField]
	public List<Vector2> hotspotUVs; //Field offset: 0x20
	[SerializeReference]
	public List<HotspotRule> limitRules; //Field offset: 0x28

	public HotspotLayout() { }

	public HotspotLayout Clone() { }

	public void Copy(HotspotLayout sourceData) { }

	public AABB GetDefaultLength(float defaultMagnification) { }

	public bool GetOptimal(AABB uvAABB, Vector3[] planePos, Vector2[] planeUV, Int32[] outlineIndices, PlaneEx plane, float defaultMagnification, out Rotation allowRotation, ref float priorty) { }

	public AABB GetRectangle() { }

	public Rotation GetRotation(PlaneEx plane) { }

	public HotspotRule GetRule(Type hotspotRuleType) { }

	public T GetRule() { }

	public void MoveDelta(Vector2 delta) { }

	public void SetRectangle(Vector2 pos0, Vector2 pos1) { }

	public void SetRule(HotspotRule rule) { }

}

