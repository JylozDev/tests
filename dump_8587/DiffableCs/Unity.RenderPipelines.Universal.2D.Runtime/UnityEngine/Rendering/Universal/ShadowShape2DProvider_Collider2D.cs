namespace UnityEngine.Rendering.Universal;

internal class ShadowShape2DProvider_Collider2D : ShadowShape2DProvider
{
	private struct MinMaxBounds
	{
		public Vector3 min; //Field offset: 0x0
		public Vector3 max; //Field offset: 0xC

		public MinMaxBounds(ref Bounds bounds) { }

		public bool Intersects(ref MinMaxBounds bounds) { }

	}

	private const float k_InitialTrim = 0,05; //Field offset: 0x0
	private List<Bounds> m_ShadowShapeBounds; //Field offset: 0x10
	private List<MinMaxBounds> m_ShadowShapeMinMaxBounds; //Field offset: 0x18
	private MinMaxBounds m_ShadowCombinedShapeMinMaxBounds; //Field offset: 0x20
	private Bounds m_LastWorldCullingBounds; //Field offset: 0x38
	private Matrix4x4 m_LastColliderSpace; //Field offset: 0x50
	private bool m_ShadowDirty; //Field offset: 0x90
	private uint m_ShadowStateHash; //Field offset: 0x94
	private PhysicsShapeGroup2D m_ShadowShapeGroup; //Field offset: 0x98

	public ShadowShape2DProvider_Collider2D() { }

	private void CalculateShadows(Collider2D collider, ShadowShape2D persistantShapeObject, Bounds worldCullingBounds) { }

	private static void ClearShapes(ShadowShape2D persistantShapeObject) { }

	private static bool CompareApproximately(ref Bounds a, ref Bounds b) { }

	public virtual void Enabled(Component sourceComponent, ShadowShape2D persistantShadowShape) { }

	private void Initialize() { }

	public virtual bool IsShapeSource(Component sourceComponent) { }

	public virtual void OnBeforeRender(Component sourceComponent, Bounds worldCullingBounds, ShadowShape2D persistantShadowShape) { }

	public virtual void OnPersistantDataCreated(Component sourceComponent, ShadowShape2D persistantShadowShapeData) { }

	private static void TransformBounds2D(Matrix4x4 transform, ref Bounds bounds) { }

}

