namespace Models.Utils.Extensions.Roulette;

public static class RouletteExtensions
{
	[CompilerGenerated]
	private struct <>c__DisplayClass11_0
	{
		public Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField; //Field offset: 0x0

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass12_0
	{
		public Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField; //Field offset: 0x0

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass14_0
	{
		public Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField; //Field offset: 0x0

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass2_0
	{
		public HashSet<Int32> redNumbers; //Field offset: 0x0

	}

	public const int BetValueSpanSize = 5; //Field offset: 0x0
	public static readonly HashSet<Int32> RedNumbers; //Field offset: 0x0

	private static RouletteExtensions() { }

	[CompilerGenerated]
	internal static void <AddBaskets>g__AddBasket|12_0(int a, int b, int c, ref <>c__DisplayClass12_0 unnamed_param_3) { }

	[CompilerGenerated]
	internal static void <AddCorners>g__AddCorner|11_0(int a, int b, ref <>c__DisplayClass11_0 unnamed_param_2) { }

	[CompilerGenerated]
	internal static void <AddSplits>g__AddSplit|14_0(int a, int b, ref <>c__DisplayClass14_0 unnamed_param_2) { }

	[CompilerGenerated]
	internal static void <BuildRedNumbers>g__AddRedBlackNumbers|2_0(int start, int end, bool firstIsRed, ref <>c__DisplayClass2_0 unnamed_param_3) { }

	private static void AddBaskets(Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField) { }

	private static void AddColumns(Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField) { }

	private static void AddCorners(Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField) { }

	private static void AddDozens(Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField) { }

	private static void AddHighLows(Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField) { }

	private static void AddOddEvens(Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField) { }

	private static void AddRedBlacks(Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField) { }

	private static void AddSixLines(Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField) { }

	private static void AddSplits(Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField) { }

	private static void AddStraights(Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField) { }

	private static void AddStreets(Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField) { }

	private static void AddTopLine(Dictionary<Int32, HashSet`1<RouletteBetDescription>> betsByField) { }

	public static void BuildBetEnum(out Dictionary<Int32, HashSet`1<RouletteBetDescription>>& betsByField) { }

	private static HashSet<Int32> BuildRedNumbers() { }

}

