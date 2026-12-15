namespace UI.NumberSuffix;

public class NumberSuffixViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Threshold, Int64> <>9__11_1; //Field offset: 0x8
		public static Func<Threshold, Int64> <>9__11_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal long <OnAfterDeserialize>b__11_0(Threshold th) { }

		internal long <OnAfterDeserialize>b__11_1(Threshold th) { }

	}

	[SerializeField]
	private List<NumberSuffixViewDescription> _list; //Field offset: 0x18
	[SerializeField]
	private Threshold[] _thresholds; //Field offset: 0x20
	private List<Threshold> _defaultThresholds; //Field offset: 0x28
	private readonly Dictionary<String, List`1<Threshold>> _thresholdsByLocale; //Field offset: 0x30
	private readonly StringBuilder _stringBuilder; //Field offset: 0x38
	private string _selectedLocaleCode; //Field offset: 0x40

	public NumberSuffixViewDescriptions() { }

	public string GetShortenedAmount(long amount, NumberFormatInfo numberFormat) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnSelectedLocaleChanged(Locale selectedLocale) { }

}

