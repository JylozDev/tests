namespace Models.Utils.Extensions;

public static class SettlementDatabaseEntitiesExtensions
{
	private static HashSet<String> _keys; //Field offset: 0x0

	public static TData GetDatabaseData(DictionaryData<String, TData> entitiesData, string databaseId) { }

	public static TData GetDatabaseData(DictionaryData<String, TData> entitiesData, string databaseId, out bool isNewData) { }

	public static void RemoveUnusedData(DictionaryData<String, TData> entitiesData, IEnumerable<String> referencesKeys) { }

	public static void RemoveUnusedData(SettlementDatabaseEntitiesData data, SettlementDatabaseEntitiesDescription references) { }

}

