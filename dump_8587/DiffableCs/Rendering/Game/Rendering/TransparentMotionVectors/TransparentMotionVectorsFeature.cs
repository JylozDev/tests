namespace Game.Rendering.TransparentMotionVectors;

public class TransparentMotionVectorsFeature : ScriptableRendererFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<MotionBlurRendererFeature> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <AddRenderPasses>b__4_0(MotionBlurRendererFeature x) { }

	}

	private TransparentDepthPostpassPass _depthPostPass; //Field offset: 0x20
	private TransparentMotionVectorsPass _motionVectorsPass; //Field offset: 0x28
	private List<MotionBlurRendererFeature> _motionBlurRendererFeatures; //Field offset: 0x30

	public TransparentMotionVectorsFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

}

