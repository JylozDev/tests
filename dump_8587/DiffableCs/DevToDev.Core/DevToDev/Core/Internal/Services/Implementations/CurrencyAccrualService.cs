namespace DevToDev.Core.Internal.Services.Implementations;

internal class CurrencyAccrualService : ICurrencyAccrualService, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CurrencyAccrualEntry, String> <>9__14_1; //Field offset: 0x8
		public static Func<IGrouping`2<String, CurrencyAccrualEntry>, String> <>9__14_2; //Field offset: 0x10
		public static Func<CurrencyAccrualEntry, String> <>9__14_4; //Field offset: 0x18
		public static Func<CurrencyAccrualEntry, Int64> <>9__14_5; //Field offset: 0x20
		public static Func<IGrouping`2<String, CurrencyAccrualEntry>, IReadOnlyDictionary`2<String, Int64>> <>9__14_3; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal string <GetResources>b__14_1(CurrencyAccrualEntry y) { }

		internal string <GetResources>b__14_2(IGrouping<String, CurrencyAccrualEntry> z) { }

		internal IReadOnlyDictionary<String, Int64> <GetResources>b__14_3(IGrouping<String, CurrencyAccrualEntry> g) { }

		internal string <GetResources>b__14_4(CurrencyAccrualEntry u) { }

		internal long <GetResources>b__14_5(CurrencyAccrualEntry t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal bool <ClearCurrencyAccrualsOfInactiveUsers>b__0(UserEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public UserEntry userEntry; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal bool <GetCurrencyAccrualsInfo>b__0(CurrencyAccrualInfoEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public UserEntry userEntry; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal bool <ClearCurrencyAccrualsOfUser>b__0(CurrencyAccrualEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public UserEntry userEntry; //Field offset: 0x10
		public EAccrualType type; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		internal bool <GetResources>b__0(CurrencyAccrualEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public EAccrualType type; //Field offset: 0x18
		public string source; //Field offset: 0x20
		public string name; //Field offset: 0x28

		public <>c__DisplayClass7_0() { }

		internal bool <AddCurrencyAccrual>b__0(CurrencyAccrualEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal bool <GetCurrencyAccrualsOfInactiveUsers>b__0(UserEntry x) { }

	}

	private IStateManager stateManager; //Field offset: 0x10
	private IRepository<UserEntry> userRepository; //Field offset: 0x18
	private IRepository<CurrencyAccrualInfoEntry> currencyAccrualInfoRepository; //Field offset: 0x20
	private IRepository<CurrencyAccrualEntry> currencyAccrualRepository; //Field offset: 0x28

	public CurrencyAccrualService(IStateManager stateManager, IRepository<UserEntry> userRepository, IRepository<CurrencyAccrualInfoEntry> currencyAccrualInfoRepository, IRepository<CurrencyAccrualEntry> currencyAccrualRepository) { }

	public override void AddCurrencyAccrual(EAccrualType type, string source, string name, int amount) { }

	public override void ClearCurrencyAccruals() { }

	public override void ClearCurrencyAccrualsOfInactiveUsers() { }

	private void ClearCurrencyAccrualsOfUser(UserEntry userEntry) { }

	public override CurrencyAccrualsEntity GetCurrencyAccruals(long numberOfCurrencies) { }

	private CurrencyAccrualInfoEntry GetCurrencyAccrualsInfo(UserEntry userEntry) { }

	public override CurrencyAccrualsEntity[] GetCurrencyAccrualsOfInactiveUsers(long numberOfCurrencies) { }

	private IReadOnlyDictionary<String, IReadOnlyDictionary`2<String, Int64>> GetResources(UserEntry userEntry, EAccrualType type, long numberOfCurrencies) { }

	public override void Release() { }

	private void UpdateCurrencyAccrualsInfo(UserEntry userEntry) { }

}

