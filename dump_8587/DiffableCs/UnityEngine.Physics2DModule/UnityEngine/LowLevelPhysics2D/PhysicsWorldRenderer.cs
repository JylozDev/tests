namespace UnityEngine.LowLevelPhysics2D;

[RequiredByNativeCode(GenerateProxy = True)]
internal static class PhysicsWorldRenderer
{
	private class DrawerGroup : IDisposable
	{
		private abstract class BaseDrawer : IDisposable
		{
			private bool m_Disposed; //Field offset: 0x10
			protected Mesh m_Mesh; //Field offset: 0x18
			protected GraphicsBuffer m_GraphicsBuffer; //Field offset: 0x20
			protected IndirectDrawIndexedArgs[] m_CommandData; //Field offset: 0x28
			protected ComputeBuffer m_ElementBuffer; //Field offset: 0x30
			protected Material m_ShaderMaterial; //Field offset: 0x38
			protected MaterialPropertyBlock m_ShaderMaterialPropertyBlock; //Field offset: 0x40
			protected readonly Bounds m_CullingBounds; //Field offset: 0x48
			protected readonly int m_ElementBufferShaderProperty; //Field offset: 0x60
			protected readonly int m_TransformPlaneShaderProperty; //Field offset: 0x64
			protected readonly int m_ThicknessShaderProperty; //Field offset: 0x68
			protected readonly int m_FillAlphaShaderProperty; //Field offset: 0x6C

			protected BaseDrawer() { }

			public override void Dispose() { }

			public abstract void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, int drawCapacity) { }

			protected Mesh GetMesh() { }

		}

		private sealed class CapsuleGeometryDrawer : BaseDrawer
		{

			public CapsuleGeometryDrawer() { }

			public virtual void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, int drawCapacity) { }

		}

		private sealed class CircleGeometryDrawer : BaseDrawer
		{

			public CircleGeometryDrawer() { }

			public virtual void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, int drawCapacity) { }

		}

		private sealed class LineDrawer : BaseDrawer
		{

			public LineDrawer() { }

			public virtual void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, int drawCapacity) { }

		}

		private sealed class PointDrawer : BaseDrawer
		{

			public PointDrawer() { }

			public virtual void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, int drawCapacity) { }

		}

		private sealed class PolygonGeometryDrawer : BaseDrawer
		{

			public PolygonGeometryDrawer() { }

			public virtual void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, int drawCapacity) { }

		}

		private BaseDrawer[] m_Drawers; //Field offset: 0x10

		public bool isValid
		{
			 get { } //Length: 9
		}

		public DrawerGroup() { }

		public override void Dispose() { }

		public void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, int drawCapacity) { }

		public bool get_isValid() { }

	}

	private static bool s_IsInitialized; //Field offset: 0x0
	private static bool s_UsingBIRP; //Field offset: 0x1
	private static CommandBuffer s_RendererCommandBuffer; //Field offset: 0x8
	private static DrawerGroup[] s_DrawerGroups; //Field offset: 0x10

	private static void BIRP_RenderAllWorlds(Camera camera) { }

	private static PhysicsAABB GetCameraViewAABB(Camera camera) { }

	[RequiredByNativeCode]
	private static void InitializeRendering() { }

	private static bool IsCameraTypeValid(Camera camera) { }

	[RequiredByNativeCode]
	private static void SendDrawResultsToCommandBuffer(PhysicsWorld physicsWorld, DrawResults drawResults, TransformPlane transformPlane, float thickness, float fillAlpha, int drawCapacity) { }

	[RequiredByNativeCode]
	private static void ShutdownRendering() { }

	private static void SRP_RenderAllWorlds(ScriptableRenderContext context, List<Camera> cameras) { }

}

