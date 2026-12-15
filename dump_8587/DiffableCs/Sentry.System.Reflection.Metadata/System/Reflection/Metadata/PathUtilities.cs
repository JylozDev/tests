namespace System.Reflection.Metadata;

[Nullable(0)]
[NullableContext(1)]
internal static class PathUtilities
{
	private const char DirectorySeparatorChar = '\u5C'; //Field offset: 0x0
	private const char AltDirectorySeparatorChar = '\u2F'; //Field offset: 0x0
	private const char VolumeSeparatorChar = '\u3A'; //Field offset: 0x0
	private static string s_platformSpecificDirectorySeparator; //Field offset: 0x0

	private static string PlatformSpecificDirectorySeparator
	{
		private get { } //Length: 249
	}

	internal static string CombinePathWithRelativePath(string root, string relativePath) { }

	private static string get_PlatformSpecificDirectorySeparator() { }

	internal static string GetFileName(string path, bool includeExtension = true) { }

	internal static int IndexOfFileName(string path) { }

}

