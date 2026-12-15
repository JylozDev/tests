namespace DevToDev.Core.Internal.Services.ABTests;

internal class SuitableExperimentsService : ISuitableExperimentsService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ABTestsExperimentStateEntity, Int64> <>9__21_1; //Field offset: 0x8
		public static Func<ABTestsExperimentConditionEntity, String> <>9__22_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal long <GetExperimentStateIdsForActiveUser>b__21_1(ABTestsExperimentStateEntity x) { }

		internal string <UpdateExperimentsMasks>b__22_0(ABTestsExperimentConditionEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public Int64[] experimentIds; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal bool <MarkAsProcessed>b__0(long x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10
		public List<Int64> actualExperimentIds; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		internal bool <GetAllExperiments>b__0(ABTestsExperimentEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public SuitableExperimentsService <>4__this; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal bool <GetExperimentStateIdsForActiveUser>b__0(ABTestsExperimentStateEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public ABTestsExperimentEntity experiment; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		internal bool <SearchCompareValue>b__0(ABTestsExperimentMaskEntity x) { }

	}

	private readonly IStateManager stateManager; //Field offset: 0x10
	private readonly IABTestsManager abTestsManager; //Field offset: 0x18
	private readonly IRepository<ABTestsExperimentEntity> abTestsExperimentRepository; //Field offset: 0x20
	private readonly IRepository<ABTestsExperimentStateEntity> abTestsExperimentStateRepository; //Field offset: 0x28
	private List<ABTestsExperimentMaskEntity> experimentsMasks; //Field offset: 0x30
	private List<Int64> temporaryProcessedExperimentIds; //Field offset: 0x38
	[CompilerGenerated]
	private ABTestsAudienceStateEntity <AudienceState>k__BackingField; //Field offset: 0x40

	public override ABTestsAudienceStateEntity AudienceState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SuitableExperimentsService(IStateManager stateManager, IABTestsManager abTestsManager, IRepository<ABTestsExperimentEntity> abTestsExperimentRepository, IRepository<ABTestsExperimentStateEntity> abTestsExperimentStateRepository) { }

	public override void AddSuitableExperiments(Int64[] suitableExperimentIds) { }

	private bool CheckComparisonResult(ABTestsExperimentConditionsKeys key, int result) { }

	private Nullable<Int64> CheckCurrentExperiment(EventEntry eventEntry, ABTestsExperimentEntity experiment) { }

	public override void ClearTemporaryProcessedExperiments() { }

	private int Compare(object leftValue, object rightValue) { }

	private bool Compare(ABTestsExperimentConditionsKeys key, object value, object compareValue) { }

	private bool CompareValues(String[] searchPath, object value, ABTestsComparisonEntity comparison) { }

	[CompilerGenerated]
	public override ABTestsAudienceStateEntity get_AudienceState() { }

	private List<ABTestsExperimentEntity> GetAllExperiments() { }

	private List<Int64> GetExperimentStateIdsForActiveUser() { }

	public override Int64[] GetSuitableExperiments() { }

	public override bool HasLocalExperiments() { }

	private bool IsArrayContainsValue(object array, object value) { }

	public override void MarkAsProcessed(Int64[] experimentIds) { }

	public override void RemoveAudienceCheckMarks() { }

	public override void ResetAudienceState() { }

	private void ResetCheckCondition(ABTestsExperimentEntity experiment, ABTestsConditionTypes conditionsType) { }

	private object SearchAudienceValue(ABTestsExperimentConditionEntity condition) { }

	private object SearchCompareValue(ABTestsExperimentConditionEntity condition, ABTestsExperimentEntity experiment, JObject eventJson, string eventCode) { }

	private object SearchFieldValue(JObject jsonObject, String[] path) { }

	public override Int64[] SearchSuitableExperiments(EventEntry eventEntry) { }

	[CompilerGenerated]
	public override void set_AudienceState(ABTestsAudienceStateEntity value) { }

	private object TryCovertValueToTargetType(object target, object value) { }

	public override void UpdateActiveAudienceState(AudienceLocalData localData, PeopleEventEntity peopleData, UserDataJson backendUserData) { }

	private void UpdateExperimentsMasks() { }

}

