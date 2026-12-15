namespace DevToDev.Migration.Gzip;

internal static class Path2
{
	internal const int MAX_PATH = 260; //Field offset: 0x0
	internal const int MAX_DIRECTORY_PATH = 248; //Field offset: 0x0
	public static readonly char DirectorySeparatorChar; //Field offset: 0x0
	public static readonly char AltDirectorySeparatorChar; //Field offset: 0x2
	public static readonly char VolumeSeparatorChar; //Field offset: 0x4
	public static readonly Char[] InvalidPathChars; //Field offset: 0x8
	internal static readonly Char[] TrimEndChars; //Field offset: 0x10
	private static readonly Char[] RealInvalidPathChars; //Field offset: 0x18
	private static readonly Char[] InvalidFileNameChars; //Field offset: 0x20
	public static readonly char PathSeparator; //Field offset: 0x28
	internal static readonly int MaxPath; //Field offset: 0x2C
	internal static readonly int MaxLongPath; //Field offset: 0x30
	private static readonly Char[] s_Base32Char; //Field offset: 0x38

	private static Path2() { }

	internal static void CheckInvalidPathChars(string path, bool checkAdditional = false) { }

	public static string GetFileName(string path) { }

	internal static bool HasIllegalCharacters(string path, bool checkAdditional) { }

}

