namespace Utils.InstancedRendering;

public static class InstancedRendererFactory
{

	public static bool CanCreateRenderer() { }

	public static InstancedRendererBase CreateRenderer(bool tryUseRendererIndirect, List<InstancedPrototype> instancedPrototypes, InstancesPerPrototype[] instancesPerPrototypes, List<OrientedBoundingRect> dynamicCullingRects, bool isLodCrossFadeEnabled, bool isShadowsEnabled, bool isDebugLodsEnabled, out INativeDisposable[] disposableData, float visibleDistanceFactor, float distanceForLodCalculations, uint renderingLayerMask, Shader depthPrePassShader) { }

}

