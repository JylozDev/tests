namespace DevToDev.Core.Internal.Migrations;

internal sealed class SdkMigrationWriter : ISdkMigrationWriter
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public ProjectEntry projectEntry; //Field offset: 0x10
		public DeviceMigrationData deviceMigrationData; //Field offset: 0x18
		public Func<UserEntry, Boolean> <>9__0; //Field offset: 0x20
		public Func<UserEntry, Boolean> <>9__1; //Field offset: 0x28

		public <>c__DisplayClass10_0() { }

		internal bool <Write>b__0(UserEntry x) { }

		internal bool <Write>b__1(UserEntry x) { }

	}

	private readonly IRepository<DeviceIdentifiersEntry> deviceIdentifiersRepository; //Field offset: 0x10
	private readonly IRepository<ProjectEntry> projectRepository; //Field offset: 0x18
	private readonly IRepository<UserEntry> userRepository; //Field offset: 0x20
	private readonly IRepository<UserParameterEntry> userParameterRepository; //Field offset: 0x28
	private readonly IRepository<UserParametersInfoEntry> userParametersInfoRepository; //Field offset: 0x30
	private readonly IRepository<TutorialStepMarkEntry> tutorialStepMarkRepository; //Field offset: 0x38
	private readonly IRepository<RealCurrencyPaymentMarkEntry> realCurrencyPaymentMarkRepository; //Field offset: 0x40

	public SdkMigrationWriter(IRepository<DeviceIdentifiersEntry> deviceIdentifiersRepository, IRepository<ProjectEntry> projectRepository, IRepository<UserEntry> userRepository, IRepository<UserParameterEntry> userParameterRepository, IRepository<UserParametersInfoEntry> userParametersInfoRepository, IRepository<TutorialStepMarkEntry> tutorialStepMarkRepository, IRepository<RealCurrencyPaymentMarkEntry> realCurrencyPaymentMarkRepository) { }

	public override bool IsReadyToWrite(string projectId) { }

	public override bool TryWrite(string projectId, DeviceMigrationData deviceMigrationData) { }

	private void Write(string projectId, DeviceMigrationData deviceMigrationData) { }

}

