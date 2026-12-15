namespace DevToDev.Core.Internal.Services.Implementations;

internal interface ICurrencyAccrualService : IReleasable
{

	public void AddCurrencyAccrual(EAccrualType type, string source, string name, int amount) { }

	public void ClearCurrencyAccruals() { }

	public void ClearCurrencyAccrualsOfInactiveUsers() { }

	public CurrencyAccrualsEntity GetCurrencyAccruals(long numberOfCurrencies) { }

	public CurrencyAccrualsEntity[] GetCurrencyAccrualsOfInactiveUsers(long numberOfCurrencies) { }

}

