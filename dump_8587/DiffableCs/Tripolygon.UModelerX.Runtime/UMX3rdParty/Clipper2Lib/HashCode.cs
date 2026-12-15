namespace UMX3rdParty.Clipper2Lib;

public struct HashCode
{
	private static readonly uint s_seed; //Field offset: 0x0
	private const uint Prime1 = 2654435761; //Field offset: 0x0
	private const uint Prime2 = 2246822519; //Field offset: 0x0
	private const uint Prime3 = 3266489917; //Field offset: 0x0
	private const uint Prime4 = 668265263; //Field offset: 0x0
	private const uint Prime5 = 374761393; //Field offset: 0x0

	private static HashCode() { }

	public static int Combine(T1 value1, T2 value2) { }

	private static uint GenerateGlobalSeed() { }

	private static uint MixEmptyState() { }

	private static uint MixFinal(uint hash) { }

	private static uint QueueRound(uint hash, uint queuedValue) { }

	public static uint RotateLeft(uint value, int offset) { }

}

