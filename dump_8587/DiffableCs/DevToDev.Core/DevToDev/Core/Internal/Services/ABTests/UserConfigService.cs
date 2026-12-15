namespace DevToDev.Core.Internal.Services.ABTests;

internal class UserConfigService : IUserConfigService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, RemoteConfigValue>, String> <>9__22_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, RemoteConfigValue>, Object> <>9__22_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <UpdateConfigState>b__22_0(KeyValuePair<String, RemoteConfigValue> x) { }

		internal object <UpdateConfigState>b__22_1(KeyValuePair<String, RemoteConfigValue> x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public ABTestsExperimentMarkerEntity marker; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal bool <GetTestExperimentConfig>b__0(ABTestsExperimentEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public ABTestsExperimentMarkerEntity marker; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal bool <ToRemoteConfigParameters>b__0(ABTestsExperimentEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public ProjectEntry activeProject; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		internal bool <GetRemoteParameters>b__0(RemoteConfigParameters x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		internal bool <GetAllExperiments>b__0(ABTestsExperimentEntity x) { }

	}

	private readonly IStateManager stateManager; //Field offset: 0x10
	private readonly IABTestsManager abTestsManager; //Field offset: 0x18
	private readonly IRepository<ABTestsExperimentEntity> abTestsExperimentRepository; //Field offset: 0x20
	private readonly IRepository<RemoteConfigParameters> remoteConfigParametersRepository; //Field offset: 0x28

	public override IDictionary<String, Object> DefaultParams
	{
		 get { } //Length: 73
		 set { } //Length: 88
	}

	public UserConfigService(IStateManager stateManager, IABTestsManager abTestsManager, IRepository<ABTestsExperimentEntity> abTestsExperimentRepository, IRepository<RemoteConfigParameters> remoteConfigParametersRepository) { }

	private object CastValue(object original, string remote) { }

	public override IDictionary<String, Object> get_DefaultParams() { }

	private ABTestsExperimentEntity[] GetAllExperiments() { }

	public override IDictionary<String, ERemoteConfigSource> GetChangedConfigParams() { }

	public override IDictionary<String, RemoteConfigValue> GetConfig() { }

	public override IDictionary<String, RemoteConfigValue> GetConfigWithoutTestingExperiment() { }

	public override int GetCurrentUserLevel() { }

	private Dictionary<String, RemoteConfigValue> GetLocalRemoteParameters() { }

	private RemoteConfigParameters GetRemoteParameters() { }

	public override IDictionary<String, RemoteConfigValue> GetTestExperimentConfig(ABTestsExperimentMarkerEntity marker) { }

	public override IDictionary<String, Object> GetUserConfig() { }

	private static bool IsEmptyArrayValue(object value) { }

	public override void ResetParametersToDefaults() { }

	public override void ResetParametersToLocal() { }

	public override void set_DefaultParams(IDictionary<String, Object> value) { }

	public override void SetCurrentUserLevel(Nullable<Int32> level) { }

	public override bool ToRemoteConfigParameters(ABTestsExperimentMarkerEntity marker = null) { }

	private void UpdateConfigState(IDictionary<String, RemoteConfigValue> config) { }

}

