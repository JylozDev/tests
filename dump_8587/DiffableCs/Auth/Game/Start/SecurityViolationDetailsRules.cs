namespace Game.Start;

public static class SecurityViolationDetailsRules
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Prefix", "Code"})]
	private static readonly ValueTuple<String, StartGameErrorCode>[] _tpmDetails; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Pattern", "Code"})]
	private static readonly ValueTuple<Regex, StartGameErrorCode>[] _tpmRegexDetails; //Field offset: 0x8

	private static SecurityViolationDetailsRules() { }

	public static StartGameErrorCode GetCode(string details) { }

	public static string GetHeader(string details) { }

}

