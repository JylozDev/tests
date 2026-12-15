namespace UnityEngine.Rendering.Universal;

public abstract class ShadowShape2DProvider
{

	protected ShadowShape2DProvider() { }

	public override void Disabled(Component sourceComponent, ShadowShape2D persistantShadowShape) { }

	public override void Enabled(Component sourceComponent, ShadowShape2D persistantShadowShape) { }

	public abstract bool IsShapeSource(Component sourceComponent) { }

	public override void OnBeforeRender(Component sourceComponent, Bounds worldCullingBounds, ShadowShape2D persistantShadowShape) { }

	public override void OnPersistantDataCreated(Component sourceComponent, ShadowShape2D persistantShadowShape) { }

	public override int Priority() { }

	public override string ProviderName(string componentName) { }

}

