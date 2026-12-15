namespace Game.Start;

public class ConfigParser
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, List`1<String>>, String> <>9__2_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, List`1<String>>, IReadOnlyList`1<String>> <>9__2_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <Parse>b__2_0(KeyValuePair<String, List`1<String>> region) { }

		internal IReadOnlyList<String> <Parse>b__2_1(KeyValuePair<String, List`1<String>> region) { }

	}

	private const string PlatformAlias = "windows"; //Field offset: 0x0

	public ConfigParser() { }

	public GameConfig Parse(GameConfigDto dto) { }

	public bool Validate(GameConfigDto dto, out string error) { }

}

