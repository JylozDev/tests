namespace System;

internal static class Marvin
{
	[CompilerGenerated]
	private static readonly ulong <DefaultSeed>k__BackingField; //Field offset: 0x0

	public static ulong DefaultSeed
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	private static Marvin() { }

	private static void Block(ref uint rp0, ref uint rp1) { }

	public static int ComputeHash32(ReadOnlySpan<Byte> data, ulong seed) { }

	public static int ComputeHash32(ref byte data, uint count, uint p0, uint p1) { }

	private static ulong GenerateSeed() { }

	[CompilerGenerated]
	public static ulong get_DefaultSeed() { }

	private static uint RotateLeft(uint value, int shift) { }

}

