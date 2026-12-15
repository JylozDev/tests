namespace UnityEngine.U2D;

[NativeType(Header = "Runtime/2D/Common/ClipperWrapper.h")]
internal struct Clipper2D
{
	internal enum ClipType : int
	{
		ctIntersection = 0,
		ctUnion = 1,
		ctDifference = 2,
		ctXor = 3,
	}

	[NativeType(Header = "Runtime/2D/Common/ClipperWrapper.h")]
	internal struct ExecuteArguments
	{
		public InitOptions initOption; //Field offset: 0x0
		public ClipType clipType; //Field offset: 0x4
		public PolyFillType subjFillType; //Field offset: 0x8
		public PolyFillType clipFillType; //Field offset: 0xC
		public bool reverseSolution; //Field offset: 0x10
		public bool strictlySimple; //Field offset: 0x11
		public bool preserveColinear; //Field offset: 0x12

		public ExecuteArguments(InitOptions inInitOption = 0, ClipType inClipType = 0, PolyFillType inSubjFillType = 0, PolyFillType inClipFillType = 0, bool inReverseSolution = false, bool inStrictlySimple = false, bool inPreserveColinear = false) { }

	}

	internal enum InitOptions : int
	{
		ioDefault = 0,
		oReverseSolution = 1,
		ioStrictlySimple = 2,
		ioPreserveCollinear = 4,
	}

	[NativeType(Header = "Runtime/2D/Common/ClipperWrapper.h")]
	internal struct PathArguments
	{
		public PolyType polyType; //Field offset: 0x0
		public bool closed; //Field offset: 0x4

		public PathArguments(PolyType inPolyType = 0, bool inClosed = false) { }

	}

	internal enum PolyFillType : int
	{
		pftEvenOdd = 0,
		pftNonZero = 1,
		pftPositive = 2,
		pftNegative = 3,
	}

	internal enum PolyType : int
	{
		ptSubject = 0,
		ptClip = 1,
	}

	internal struct Solution : IDisposable
	{
		public NativeArray<Vector2> points; //Field offset: 0x0
		public NativeArray<Int32> pathSizes; //Field offset: 0x10
		public NativeArray<Rect> boundingRect; //Field offset: 0x20

		public override void Dispose() { }

	}


	public static void Execute(ref Solution solution, NativeArray<Vector2> inPoints, NativeArray<Int32> inPathSizes, NativeArray<PathArguments> inPathArguments, ExecuteArguments inExecuteArguments, Allocator inSolutionAllocator, int inIntScale = 65536, bool useRounding = false) { }

	[NativeMethod(Name = "Clipper2D::Execute", IsFreeFunction = True, IsThreadSafe = True)]
	private static Rect Internal_Execute(out IntPtr outClippedPoints, out int outClippedPointsCount, out IntPtr outClippedPathSizes, out int outClippedPathCount, IntPtr inPoints, int inPointCount, IntPtr inPathSizes, IntPtr inPathArguments, int inPathCount, ExecuteArguments inExecuteArguments, float inIntScale, bool useRounding) { }

	[NativeMethod(Name = "Clipper2D::Execute_Cleanup", IsFreeFunction = True, IsThreadSafe = True)]
	private static void Internal_Execute_Cleanup(IntPtr inPoints, IntPtr inPathSizes) { }

	private static void Internal_Execute_Injected(out IntPtr outClippedPoints, out int outClippedPointsCount, out IntPtr outClippedPathSizes, out int outClippedPathCount, IntPtr inPoints, int inPointCount, IntPtr inPathSizes, IntPtr inPathArguments, int inPathCount, in ExecuteArguments inExecuteArguments, float inIntScale, bool useRounding, out Rect ret) { }

}

