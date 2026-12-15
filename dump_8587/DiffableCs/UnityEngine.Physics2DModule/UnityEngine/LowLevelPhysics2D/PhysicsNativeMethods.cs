namespace UnityEngine.LowLevelPhysics2D;

[IsReadOnly]
[RequiredByNativeCode(GenerateProxy = True)]
internal struct PhysicsNativeMethods
{
	private struct FastWriteTransformsJob : IJobParallelForTransform
	{
		public NativeArray<TransformWriteTween> TransformWriteTweens; //Field offset: 0x0
		[ReadOnly]
		public TransformPlane TransformPlane; //Field offset: 0x10
		[ReadOnly]
		public bool TransformTweening; //Field offset: 0x14

		public override void Execute(int index, TransformAccess transform) { }

	}

	private struct Slow3DWriteTransformsJob : IJobParallelForTransform
	{
		public NativeArray<TransformWriteTween> TransformWriteTweens; //Field offset: 0x0
		[ReadOnly]
		public TransformPlane TransformPlane; //Field offset: 0x10
		[ReadOnly]
		public bool TransformTweening; //Field offset: 0x14

		public override void Execute(int index, TransformAccess transform) { }

	}

	private struct WriteTransformTweensJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<TransformWriteTween> TransformWriteTweens; //Field offset: 0x0
		[ReadOnly]
		public TransformWriteMode TransformWriteMode; //Field offset: 0x10
		[ReadOnly]
		public TransformPlane TransformPlane; //Field offset: 0x14
		[ReadOnly]
		public float InterpolationTime; //Field offset: 0x18
		[ReadOnly]
		public float ExtrapolationTime; //Field offset: 0x1C

		public override void Execute(int index, TransformAccess transform) { }

	}

	private static TransformAccessArray[] s_WorldTransformAccessArrays; //Field offset: 0x0

	private static PhysicsNativeMethods() { }

	[RequiredByNativeCode]
	private static void CreateWorldTransformAccessArray(PhysicsWorld world, int capacity, int desiredJobCount) { }

	[RequiredByNativeCode]
	private static void DestroyWorldTransformAccessArray(PhysicsWorld world) { }

	private static TransformAccessArray GetWorldTransformAccessArray(PhysicsWorld world) { }

	[RequiredByNativeCode]
	private static void WriteTransformTweens(PhysicsWorld world, double lastSimulationTimestamp, float lastSimulationDeltaTime, TransformWriteMode transformWriteMode, TransformPlane transformPlane, PhysicsBuffer transformWriteTweensBuffer) { }

	[RequiredByNativeCode]
	private static void WriteWorldTransforms(PhysicsWorld world, TransformWriteMode transformWriteMode, TransformPlane transformPlane, int eventCount, bool transformTweening) { }

}

