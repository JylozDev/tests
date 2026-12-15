namespace System.Numerics;

internal static class BitOperations
{

	private static ReadOnlySpan<Byte> Log2DeBruijn
	{
		private get { } //Length: 76
	}

	private static ReadOnlySpan<Byte> get_Log2DeBruijn() { }

	public static int Log2(uint value) { }

	private static int Log2SoftwareFallback(uint value) { }

}

