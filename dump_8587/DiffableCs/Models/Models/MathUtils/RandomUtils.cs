namespace Models.MathUtils;

public static class RandomUtils
{
	private static ulong _seed; //Field offset: 0x0

	private static RandomUtils() { }

	public static ulong GenerateSeed() { }

	public static double GetNextDouble(ulong seed, out ulong nextSeed) { }

	public static float GetNextFloat(ulong seed, out ulong nextSeed) { }

	public static int GetNextInt(ulong seed, out ulong nextSeed) { }

	public static long GetNextLong(ulong seed, out ulong nextSeed) { }

}

