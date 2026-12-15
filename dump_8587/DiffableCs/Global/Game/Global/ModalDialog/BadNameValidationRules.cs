namespace Game.Global.ModalDialog;

public static class BadNameValidationRules
{
	private static readonly HashSet<String> _badNames; //Field offset: 0x0
	private static readonly Regex _afroBadWordRegex; //Field offset: 0x8
	private static readonly Regex _sexBadWordRegex; //Field offset: 0x10
	private static readonly Regex _genitalBadWordRegex; //Field offset: 0x18
	private static readonly Regex _extremistBadWordRegex; //Field offset: 0x20

	private static BadNameValidationRules() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void InitializeOnStartup() { }

	public static bool IsValid(string name) { }

}

