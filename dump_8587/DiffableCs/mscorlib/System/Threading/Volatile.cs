namespace System.Threading;

public static class Volatile
{
	private struct VolatileBoolean
	{
		public bool Value; //Field offset: 0x0

	}

	private struct VolatileInt32
	{
		public int Value; //Field offset: 0x0

	}

	private struct VolatileObject
	{
		public object Value; //Field offset: 0x0

	}

	private struct VolatileSingle
	{
		public float Value; //Field offset: 0x0

	}

	private struct VolatileUInt32
	{
		public uint Value; //Field offset: 0x0

	}


	[Intrinsic]
	public static bool Read(ref bool location) { }

	[Intrinsic]
	public static int Read(ref int location) { }

	[Intrinsic]
	public static float Read(ref float location) { }

	[CLSCompliant(False)]
	[Intrinsic]
	public static uint Read(ref uint location) { }

	[Intrinsic]
	public static T Read(ref T location) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public static long Read(ref long location) { }

	[Intrinsic]
	public static void Write(ref bool location, bool value) { }

	[Intrinsic]
	public static void Write(ref int location, int value) { }

	[Intrinsic]
	public static void Write(ref float location, float value) { }

	[CLSCompliant(False)]
	[Intrinsic]
	public static void Write(ref uint location, uint value) { }

	[Intrinsic]
	public static void Write(ref T location, T value) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public static void Write(ref long location, long value) { }

}

