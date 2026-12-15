namespace Models.Models.ReportedSettlementNames;

public class ReportedSettlementNamesModel
{
	private readonly DictionaryData<Int32, IPrimitiveData`1<Int64>> _data; //Field offset: 0x10

	public static int MaxKey
	{
		 get { } //Length: 269
	}

	public ReportedSettlementNamesModel(DictionaryData<Int32, IPrimitiveData`1<Int64>> data) { }

	public void Add(SectorDescription sector, SettlementDescription settlement, long now) { }

	public bool CheckReport(SectorDescription sector, SettlementDescription settlement, long now) { }

	public void Clear() { }

	public static int get_MaxKey() { }

	private static int GetKey(SectorDescription sector, SettlementDescription settlement) { }

	private void RemoveOldestReport() { }

}

