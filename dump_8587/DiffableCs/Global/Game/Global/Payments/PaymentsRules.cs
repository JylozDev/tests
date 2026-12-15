namespace Game.Global.Payments;

public static class PaymentsRules
{
	private static readonly Dictionary<SteamCurrencyDescription, SteamLanguageDescription> _currencyLanguages; //Field offset: 0x0

	private static PaymentsRules() { }

	private static SteamCurrencyDescription GetPriceCurrency(TransactionTierDescription tier, SteamCurrencyDescription userCurrency) { }

	public static SteamLanguageDescription GetSteamLanguage(TransactionTierDescription tier, SteamCurrencyDescription currency) { }

	public static bool TryGetPrice(TransactionTierDescription tier, SteamCurrencyDescription userCurrency, out SteamCurrencyDescription currency, out int amount) { }

	public static bool TryGetTransaction(TransactionTierDescription tier, out TransactionDescription transaction) { }

}

