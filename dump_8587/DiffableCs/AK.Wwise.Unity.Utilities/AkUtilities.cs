//Type is in global namespace

public class AkUtilities
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Assembly, Boolean> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <IsRunningTest>b__4_0(Assembly a) { }

	}

	internal class ShortIDGenerator
	{
		private const uint s_prime32 = 16777619; //Field offset: 0x0
		private const uint s_offsetBasis32 = 2166136261; //Field offset: 0x0
		private static byte s_hashSize; //Field offset: 0x0
		private static uint s_mask; //Field offset: 0x4

		public static byte HashSize
		{
			 get { } //Length: 78
			 set { } //Length: 112
		}

		private static ShortIDGenerator() { }

		public ShortIDGenerator() { }

		public static uint Compute(string in_name) { }

		public static byte get_HashSize() { }

		public static void set_HashSize(byte value) { }

	}


	public AkUtilities() { }

	public static void FixSlashes(ref string path, char separatorChar, char badChar, bool addTrailingSlash) { }

	public static void FixSlashes(ref string path) { }

	public static void FixSlashes(ref string path, bool addTrailingSlash) { }

	public static string GetPathInPackage(string relativePath) { }

	public static bool IsRunningTest() { }

}

