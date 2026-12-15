namespace DevToDev.Core.Internal.Services.Implementations;

internal interface ILevelResourceService : IReleasable
{

	public void AddAccrualResource(EAccrualType type, string name, int amount) { }

	public void AddSpentResources(IReadOnlyDictionary<String, Int32> resources) { }

	public void ClearResources() { }

	public IReadOnlyDictionary<String, Int64> GetBoughtResources(long numberOfCurrencies) { }

	public IReadOnlyDictionary<String, Int64> GetEarnedResources(long numberOfCurrencies) { }

	public IReadOnlyDictionary<String, Int64> GetSpentResources(long numberOfCurrencies) { }

}

