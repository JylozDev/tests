//Type is in global namespace

public static class PCG32
{
	private const ulong _mult = 6364136223846793005; //Field offset: 0x0
	private const ulong _inc = 1442695040888963407; //Field offset: 0x0

	public static ulong GenerateState(ulong seed) { }

	public static double GetNextDouble(ulong state, out ulong nextState) { }

	public static float GetNextFloat(ulong state, out ulong nextState) { }

	public static int GetNextInt(ulong state, out ulong nextState) { }

	public static long GetNextLong(ulong state, out ulong nextState) { }

	public static uint GetNextUInt(ulong state, out ulong nextState) { }

	public static ulong GetNextULong(ulong state, out ulong nextState) { }

	private static uint Next(ulong state, out ulong nextState) { }

	private static ulong Step(ulong state, ulong inc) { }

}

