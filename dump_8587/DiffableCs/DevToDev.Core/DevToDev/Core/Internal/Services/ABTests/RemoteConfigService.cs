namespace DevToDev.Core.Internal.Services.ABTests;

internal class RemoteConfigService : IRemoteConfigService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ABTestsExperimentEntity, Int64> <>9__16_0; //Field offset: 0x8
		public static Func<ABTestsExperimentStateEntity, Int64> <>9__18_0; //Field offset: 0x10
		public static Func<ABTestsExperimentEntity, Int64> <>9__19_1; //Field offset: 0x18
		public static Func<ABTestsExperimentParameterEntity, String> <>9__21_1; //Field offset: 0x20
		public static Func<KeyValuePair`2<String, Object>, Boolean> <>9__27_0; //Field offset: 0x28
		public static Func<KeyValuePair`2<String, Object>, String> <>9__27_1; //Field offset: 0x30
		public static Func<KeyValuePair`2<String, Object>, Boolean> <>9__27_2; //Field offset: 0x38
		public static Func<KeyValuePair`2<String, Object>, String> <>9__27_3; //Field offset: 0x40
		public static Func<ABTestsExperimentStateEntity, ABTestsExperimentMarkerEntity> <>9__30_1; //Field offset: 0x48
		public static Func<ABTestsExperimentMarkerEntity, Boolean> <>9__30_2; //Field offset: 0x50
		public static Func<ABTestsExperimentConditionJson, ABTestsExperimentConditionEntity> <>9__43_0; //Field offset: 0x58
		public static Func<ABTestsExperimentParameterJson, ABTestsExperimentParameterEntity> <>9__43_1; //Field offset: 0x60

		private static <>c() { }

		public <>c() { }

		internal long <ApplyExperiments>b__16_0(ABTestsExperimentEntity x) { }

		internal bool <ApplyNewRemoteParameters>b__27_0(KeyValuePair<String, Object> item) { }

		internal string <ApplyNewRemoteParameters>b__27_1(KeyValuePair<String, Object> item) { }

		internal bool <ApplyNewRemoteParameters>b__27_2(KeyValuePair<String, Object> item) { }

		internal string <ApplyNewRemoteParameters>b__27_3(KeyValuePair<String, Object> item) { }

		internal long <CreateExperimentState>b__18_0(ABTestsExperimentStateEntity x) { }

		internal long <DeleteExpiredExperiments>b__19_1(ABTestsExperimentEntity x) { }

		internal ABTestsExperimentMarkerEntity <GetActiveExperimentMarker>b__30_1(ABTestsExperimentStateEntity x) { }

		internal bool <GetActiveExperimentMarker>b__30_2(ABTestsExperimentMarkerEntity x) { }

		internal string <GetExperimentParameterKeys>b__21_1(ABTestsExperimentParameterEntity x) { }

		internal ABTestsExperimentConditionEntity <UpdateExperiment>b__43_0(ABTestsExperimentConditionJson x) { }

		internal ABTestsExperimentParameterEntity <UpdateExperiment>b__43_1(ABTestsExperimentParameterJson x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public List<Int64> experimentIdsForDelete; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal bool <ApplyExperiments>b__1(ABTestsExperimentEntity x) { }

		internal bool <ApplyExperiments>b__2(ABTestsExperimentStateEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_1
	{
		public ABTestsExperimentJson remoteExperiment; //Field offset: 0x10

		public <>c__DisplayClass16_1() { }

		internal bool <ApplyExperiments>b__3(ABTestsExperimentEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public long now; //Field offset: 0x10
		public Int64[] completedExperimentsIds; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal bool <DeleteExpiredExperiments>b__0(ABTestsExperimentEntity x) { }

		internal bool <DeleteExpiredExperiments>b__2(ABTestsExperimentStateEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public Int64[] userIds; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		internal bool <DeleteInactiveExperimentsState>b__0(ABTestsExperimentStateEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public long experimentId; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal bool <GetExperimentParameterKeys>b__0(ABTestsExperimentEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public ABTestsExperimentMarkerEntity marker; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		internal bool <ActiveExperimentIsExpired>b__0(ABTestsExperimentEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10
		public UserEntry activeUser; //Field offset: 0x18

		public <>c__DisplayClass29_0() { }

		internal bool <GetRemoteParameters>b__0(RemoteConfigParameters x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal bool <GetActiveExperimentMarker>b__0(ABTestsExperimentStateEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		public Int64[] experimentIds; //Field offset: 0x10

		public <>c__DisplayClass38_0() { }

		internal bool <MarkAsRefused>b__0(ABTestsExperimentStateEntity x) { }

		internal bool <MarkAsRefused>b__1(long x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10

		public <>c__DisplayClass40_0() { }

		internal bool <GetAbTestsProject>b__0(ABTestsProjectEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		public long experimentId; //Field offset: 0x10

		public <>c__DisplayClass44_0() { }

		internal bool <UpdateExperimentState>b__0(ABTestsExperimentStateEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10

		public <>c__DisplayClass47_0() { }

		internal bool <GetAllExperiments>b__0(ABTestsExperimentEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass48_0() { }

		internal bool <GetExperimentStatesForActiveUser>b__0(ABTestsExperimentStateEntity x) { }

	}

	private readonly IStateManager stateManager; //Field offset: 0x10
	private readonly IABTestsManager abTestsManager; //Field offset: 0x18
	private readonly IRepository<ABTestsProjectEntity> abTestsProjectRepository; //Field offset: 0x20
	private readonly IRepository<RemoteConfigParameters> remoteConfigParametersRepository; //Field offset: 0x28
	private readonly IRepository<ABTestsExperimentEntity> abTestsExperimentRepository; //Field offset: 0x30
	private readonly IRepository<ABTestsExperimentStateEntity> abTestsExperimentStateRepository; //Field offset: 0x38

	public RemoteConfigService(IStateManager stateManager, IABTestsManager abTestsManager, IRepository<ABTestsProjectEntity> abTestsProjectRepository, IRepository<ABTestsExperimentEntity> abTestsExperimentRepository, IRepository<RemoteConfigParameters> remoteConfigParametersRepository, IRepository<ABTestsExperimentStateEntity> abTestsExperimentStateRepository) { }

	public override bool ActiveExperimentIsExpired() { }

	public override void ApplyABTestConfig(RemoteConfigJson remoteConfig) { }

	public override void ApplyExperiments(ABTestsExperimentJson[] remoteExperiments) { }

	public override RemoteConfigDiff ApplyNewRemoteParameters(RemoteConfigJson json) { }

	private static bool AreDictionariesEqual(IDictionary<String, Object> left, IDictionary<String, Object> right) { }

	private static bool AreValuesEqual(object left, object right) { }

	public override void ClearUpdatedKeys() { }

	public override void ClearVersion() { }

	public override void CreateExperimentState() { }

	public override void DeleteActiveConfig() { }

	private void DeleteExperiments(ABTestsExperimentEntity[] experiments) { }

	private void DeleteExperimentStates(ABTestsExperimentStateEntity[] experimentStates) { }

	public override void DeleteExpiredExperiments() { }

	public override void DeleteInactiveExperimentsState(Int64[] userIds) { }

	private static void EnrichDiff(string key, object value, RemoteConfigDiff diff) { }

	private ABTestsProjectEntity GetAbTestsProject() { }

	public override Nullable<Int64> GetABTestsProjectVersion() { }

	private ABTestsExperimentMarkerEntity GetActiveExperimentMarker() { }

	public override String[] GetActiveExperimentParameterKeys() { }

	public override String[] GetActualRemoteDefaultKeys() { }

	private ABTestsExperimentEntity[] GetAllExperiments() { }

	public override String[] GetExperimentParameterKeys(long experimentId) { }

	private ABTestsExperimentStateEntity[] GetExperimentStatesForActiveUser() { }

	public override Nullable<Int64> GetLastSavedRemoteVersion() { }

	private RemoteConfigParameters GetRemoteParameters() { }

	public override Nullable<Int64> GetRemoteParametersVersion() { }

	public override bool GetResetConfigState() { }

	public override ABTestsUserPropertiesEntity GetUserProperties() { }

	public override bool HasNotAppliedRemoteParameters() { }

	public override void InvalidateActiveConfig() { }

	private static bool IsEmptyArrayValue(object value) { }

	public override void MarkAsRefused(Int64[] experimentIds) { }

	public override void PrepareInitialState() { }

	public override void ResetParametersVersion() { }

	private void SaveExperiment(long projectId, ABTestsExperimentJson json) { }

	private void SaveExperimentState(long userId, long experimentId) { }

	public override void SaveUpdatedKeys(IDictionary<String, ERemoteConfigSource> keys) { }

	public override void SetResetConfigState(bool flag) { }

	private static JToken ToToken(object value) { }

	public override RemoteConfigDiff UpdateCurrentRemoteParameters(RemoteConfigJson json) { }

	private Nullable<Int64> UpdateExperiment(ABTestsExperimentEntity localEexperiment, ABTestsExperimentJson remoteExperiment) { }

	private void UpdateExperimentState(long experimentId) { }

}

