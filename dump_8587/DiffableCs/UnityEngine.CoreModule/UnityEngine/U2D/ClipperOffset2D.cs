namespace UnityEngine.U2D;

[NativeType(Header = "Runtime/2D/Common/ClipperOffsetWrapper.h")]
internal struct ClipperOffset2D
{
	internal enum EndType : int
	{
		etClosedPolygon = 0,
		etClosedLine = 1,
		etOpenButt = 2,
		etOpenSquare = 3,
		etOpenRound = 4,
	}

	internal enum JoinType : int
	{
		jtSquare = 0,
		jtRound = 1,
		jtMiter = 2,
	}

	[NativeType(Header = "Runtime/2D/Common/ClipperOffsetWrapper.h")]
	internal struct PathArguments
	{
		public JoinType joinType; //Field offset: 0x0
		public EndType endType; //Field offset: 0x4

	}

	internal struct Solution
	{
		public NativeArray<Vector2> points; //Field offset: 0x0
		public NativeArray<Int32> pathSizes; //Field offset: 0x10

		public void Dispose() { }

	}


	public static void Execute(ref Solution solution, NativeArray<Vector2> inPoints, NativeArray<Int32> inPathSizes, NativeArray<PathArguments> inPathArguments, Allocator inSolutionAllocator, double inDelta = 0, double inMiterLimit = 2, double inRoundPrecision = 0,25, double inArcTolerance = 0, double inIntScale = 65536, bool useRounding = false) { }

	[NativeMethod(Name = "ClipperOffset2D::Execute", IsFreeFunction = True, IsThreadSafe = True)]
	private static void Internal_Execute(out IntPtr outClippedPoints, out int outClippedPointsCount, out IntPtr outClippedPathSizes, out int outClippedPathCount, IntPtr inPoints, int inPointCount, IntPtr inPathSizes, IntPtr inPathArguments, int inPathCount, double inDelta, double inMiterLimit, double inRoundPrecision, double inArcTolerance, double inIntScale, bool useRounding) { }

	[NativeMethod(Name = "ClipperOffset2D::Execute_Cleanup", IsFreeFunction = True, IsThreadSafe = True)]
	private static void Internal_Execute_Cleanup(IntPtr inPoints, IntPtr inPathSizes) { }

}

