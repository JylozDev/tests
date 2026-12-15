namespace Models.Data;

public class ReportsData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int64, IPrimitiveData`1<Int64>> <>9__0_0; //Field offset: 0x8
		public static Func<Int32, IPrimitiveData`1<Int64>> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<Int64> <.ctor>b__0_0(long _) { }

		internal IPrimitiveData<Int64> <.ctor>b__0_1(int _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SendReportExpiringResourceTs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <SendReportExpiringResourceAmount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly DictionaryData<Int64, IPrimitiveData`1<Int64>> <ReportedPlayers>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly DictionaryData<Int32, IPrimitiveData`1<Int64>> <ReportedSettlementNames>k__BackingField; //Field offset: 0x38

	public DictionaryData<Int64, IPrimitiveData`1<Int64>> ReportedPlayers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, IPrimitiveData`1<Int64>> ReportedSettlementNames
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> SendReportExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> SendReportExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReportsData() { }

	[CompilerGenerated]
	public DictionaryData<Int64, IPrimitiveData`1<Int64>> get_ReportedPlayers() { }

	[CompilerGenerated]
	public DictionaryData<Int32, IPrimitiveData`1<Int64>> get_ReportedSettlementNames() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_SendReportExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SendReportExpiringResourceTs() { }

}

