namespace UI;

[Extension]
public static class CurrencyDescription
{
	private const char DirtyCash = '\u24'; //Field offset: 0x0
	private const char CleanMoney = '\u24A4'; //Field offset: 0x0
	private const char Crypto = '\u24A9'; //Field offset: 0x0
	private const char CopSalary = '\u24D2'; //Field offset: 0x0
	private const char Chip = '\u24DD'; //Field offset: 0x0
	private const char BattlePass = '\uE007'; //Field offset: 0x0
	private static readonly Boolean[] _letterBeforeValues; //Field offset: 0x0
	private static readonly Char[] _currencyLetters; //Field offset: 0x8
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"opener", "closer"})]
	private static readonly ValueTuple<String, String>[2] _currencyDecorators; //Field offset: 0x10
	private static readonly CultureInfo _currencyCulture; //Field offset: 0x18
	private static readonly StringBuilder _stringBuilder; //Field offset: 0x20

	private static CurrencyDescription() { }

	[Extension]
	public static Money AsMoney(int amount, Currency currency, Decorator decorator = 0, Sign sign = 0, NumberSuffixViewDescriptions numberSuffix = null) { }

	[Extension]
	public static MoneyFloat AsMoney(float amount, Currency currency, Decorator decorator = 0, Sign sign = 0) { }

	[Extension]
	public static Money AsMoney(long amount, Currency currency, Decorator decorator = 0, Sign sign = 0, NumberSuffixViewDescriptions numberSuffix = null) { }

	public static int ConvertMoneyStringToInt(Currency currency, string text) { }

	public static string ConvertMoneyToString(Money money) { }

	public static string ConvertMoneyToString(MoneyFloat money) { }

	public static string ConvertMoneyToStringWithOutDecoration(Money money) { }

	public static char GetCurrencyLetter(Currency currency) { }

	private static bool IsWholeValueDecorator(Decorator decorator) { }

}

