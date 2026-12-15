namespace UnityEngine.Rendering.Universal;

internal class ShadowShape2DProvider_SpriteRenderer : ShadowShape2DProvider
{
	private const float k_InitialTrim = 0,05; //Field offset: 0x0
	private ShadowShape2D m_PersistantShapeData; //Field offset: 0x10
	private SpriteDrawMode m_CurrentDrawMode; //Field offset: 0x18
	private Vector2 m_CurrentDrawModeSize; //Field offset: 0x1C

	public ShadowShape2DProvider_SpriteRenderer() { }

	public virtual void Disabled(Component sourceComponent, ShadowShape2D persistantShadowShape) { }

	public virtual void Enabled(Component sourceComponent, ShadowShape2D persistantShadowShape) { }

	public virtual bool IsShapeSource(Component sourceComponent) { }

	public virtual void OnBeforeRender(Component sourceComponent, Bounds worldCullingBounds, ShadowShape2D persistantShadowShape) { }

	public virtual void OnPersistantDataCreated(Component sourceComponent, ShadowShape2D persistantShadowShape) { }

	public virtual int Priority() { }

	private void SetFullRectShapeData(SpriteRenderer spriteRenderer, ShadowShape2D shadowShape2D) { }

	private void SetPersistantShapeData(Sprite sprite, ShadowShape2D shadowShape2D, NativeSlice<Vector3> vertexSlice) { }

	private void TryToSetPersistantShapeData(SpriteRenderer spriteRenderer, ShadowShape2D persistantShadowShape, bool force) { }

	private void UpdatePersistantShapeData(SpriteRenderer spriteRenderer) { }

}

