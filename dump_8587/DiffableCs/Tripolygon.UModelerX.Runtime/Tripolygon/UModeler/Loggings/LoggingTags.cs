namespace Tripolygon.UModeler.Loggings;

public static class LoggingTags
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, String> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <UpdateHash>b__13_0(string item) { }

	}

	private static string tagText; //Field offset: 0x0
	private static bool isTagsEnabled; //Field offset: 0x8
	private static HashSet<String> tagHash; //Field offset: 0x10
	private static String[] tags; //Field offset: 0x18

	public static bool IsTagsEnabled
	{
		 get { } //Length: 79
		 set { } //Length: 84
	}

	public static string Tag
	{
		 get { } //Length: 78
		 set { } //Length: 252
	}

	public static String[] Tags
	{
		 get { } //Length: 79
	}

	private static LoggingTags() { }

	public static bool Contains(String[] tags) { }

	public static bool get_IsTagsEnabled() { }

	public static string get_Tag() { }

	public static String[] get_Tags() { }

	public static void set_IsTagsEnabled(bool value) { }

	public static void set_Tag(string value) { }

	private static void UpdateHash() { }

}

