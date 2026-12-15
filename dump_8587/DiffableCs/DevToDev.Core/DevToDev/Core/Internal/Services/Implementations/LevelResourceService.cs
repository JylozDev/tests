namespace DevToDev.Core.Internal.Services.Implementations;

internal sealed class LevelResourceService : ILevelResourceService, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LevelResourceEntry, String> <>9__10_1; //Field offset: 0x8
		public static Func<LevelResourceEntry, Int64> <>9__10_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <GetResources>b__10_1(LevelResourceEntry y) { }

		internal long <GetResources>b__10_2(LevelResourceEntry z) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public ResourceType type; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal bool <GetResources>b__0(LevelResourceEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <ClearResources>b__0(LevelResourceEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public ResourceType type; //Field offset: 0x18
		public string name; //Field offset: 0x20

		public <>c__DisplayClass9_0() { }

		internal bool <AddResource>b__0(LevelResourceEntry x) { }

	}

	private IStateManager stateManager; //Field offset: 0x10
	private IRepository<LevelResourceEntry> levelResourceRepository; //Field offset: 0x18

	public LevelResourceService(IStateManager stateManager, IRepository<LevelResourceEntry> levelResourceRepository) { }

	public override void AddAccrualResource(EAccrualType type, string name, int amount) { }

	private void AddResource(ResourceType type, string name, int amount) { }

	public override void AddSpentResources(IReadOnlyDictionary<String, Int32> resources) { }

	public override void ClearResources() { }

	public override IReadOnlyDictionary<String, Int64> GetBoughtResources(long numberOfCurrencies) { }

	public override IReadOnlyDictionary<String, Int64> GetEarnedResources(long numberOfCurrencies) { }

	private IReadOnlyDictionary<String, Int64> GetResources(ResourceType type, long numberOfCurrencies) { }

	public override IReadOnlyDictionary<String, Int64> GetSpentResources(long numberOfCurrencies) { }

	public override void Release() { }

}

