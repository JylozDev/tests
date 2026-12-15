namespace DevToDev.Core.Internal.Services.ABTests;

internal class InvolvedExperimentsService : IInvolvedExperimentsService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ABTestsExperimentStateEntity, Boolean> <>9__13_0; //Field offset: 0x8
		public static Func<ABTestsExperimentStateEntity, Boolean> <>9__19_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <IsUserHasInvolvedGroup>b__13_0(ABTestsExperimentStateEntity x) { }

		internal bool <SearchInvolvedExperimentState>b__19_0(ABTestsExperimentStateEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public ABTestsExperimentMarkerEntity experimentMarker; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		internal bool <IsExperimentTesting>b__0(ABTestsExperimentEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public UserEntry user; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		internal bool <GetExperimentStates>b__0(ABTestsExperimentStateEntity x) { }

	}

	private readonly IStateManager stateManager; //Field offset: 0x10
	private readonly IABTestsManager abTestsManager; //Field offset: 0x18
	private readonly IRepository<ABTestsExperimentEntity> abTestsExperimentRepository; //Field offset: 0x20
	private readonly IRepository<ABTestsExperimentStateEntity> abTestsExperimentStateRepository; //Field offset: 0x28
	private ABTestsExperimentMarkerEntity experimentMarker; //Field offset: 0x30
	private bool isExperimentActivated; //Field offset: 0x38

	public InvolvedExperimentsService(IStateManager stateManager, IABTestsManager abTestsManager, IRepository<ABTestsExperimentEntity> abTestsExperimentRepository, IRepository<ABTestsExperimentStateEntity> abTestsExperimentStateRepository) { }

	[CompilerGenerated]
	private bool <ActivateExperimentMarker>b__7_0(ABTestsExperimentStateEntity x) { }

	public override void ActivateExperimentMarker() { }

	public override void CacheExperimentMarker(ABTestsExperimentMarkerEntity involvedExperiments) { }

	public override void ClearExperimentMarker() { }

	public override ABTestsExperimentMarkerEntity GetCacheExperimentMarker() { }

	private ABTestsExperimentStateEntity[] GetExperimentStates(UserEntry user) { }

	public override bool IsActiveExperimentStarted() { }

	public override bool IsExperimentTesting(ABTestsExperimentMarkerEntity experimentMarker) { }

	public override bool IsMarkedExperimentFound() { }

	public override bool IsUserHasInvolvedGroup(UserEntry user) { }

	private void ResetSearchInvolvedExperiment() { }

	private ABTestsExperimentStateEntity SearchInvolvedExperimentState() { }

	public override void StartActiveExperiment() { }

	public override void StopActiveExperiment() { }

	public override ABTestsExperimentMarkerEntity TryLoadExperimentMarker() { }

}

