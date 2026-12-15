namespace DevToDev.Core.Internal.Storages;

internal sealed class RepositoriesInjectModule : InjectModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResolutionRoot, IRepository`1<CurrencyAccrualInfoEntry>> <>9__0_0; //Field offset: 0x8
		public static Func<IResolutionRoot, IRepository`1<CurrencyAccrualEntry>> <>9__0_1; //Field offset: 0x10
		public static Func<IResolutionRoot, IRepository`1<DeviceIdentifiersEntry>> <>9__0_2; //Field offset: 0x18
		public static Func<IResolutionRoot, IRepository`1<EventEntry>> <>9__0_3; //Field offset: 0x20
		public static Func<IResolutionRoot, IRepository`1<LevelResourceEntry>> <>9__0_4; //Field offset: 0x28
		public static Func<IResolutionRoot, IRepository`1<PackageEntry>> <>9__0_5; //Field offset: 0x30
		public static Func<IResolutionRoot, IRepository`1<ProjectEntry>> <>9__0_6; //Field offset: 0x38
		public static Func<IResolutionRoot, IRepository`1<SdkToolsEntry>> <>9__0_7; //Field offset: 0x40
		public static Func<IResolutionRoot, IRepository`1<RealCurrencyPaymentMarkEntry>> <>9__0_8; //Field offset: 0x48
		public static Func<IResolutionRoot, IRepository`1<TutorialStepMarkEntry>> <>9__0_9; //Field offset: 0x50
		public static Func<IResolutionRoot, IRepository`1<UserEntry>> <>9__0_10; //Field offset: 0x58
		public static Func<IResolutionRoot, IRepository`1<UserParameterEntry>> <>9__0_11; //Field offset: 0x60
		public static Func<IResolutionRoot, IRepository`1<UserParametersInfoEntry>> <>9__0_12; //Field offset: 0x68
		public static Func<IResolutionRoot, IRepository`1<ABTestsProjectEntity>> <>9__0_13; //Field offset: 0x70
		public static Func<IResolutionRoot, IRepository`1<ABTestsExperimentEntity>> <>9__0_14; //Field offset: 0x78
		public static Func<IResolutionRoot, IRepository`1<ABTestsExperimentStateEntity>> <>9__0_15; //Field offset: 0x80
		public static Func<IResolutionRoot, IRepository`1<RemoteConfigParameters>> <>9__0_16; //Field offset: 0x88

		private static <>c() { }

		public <>c() { }

		internal IRepository<CurrencyAccrualInfoEntry> <Load>b__0_0(IResolutionRoot kernel) { }

		internal IRepository<CurrencyAccrualEntry> <Load>b__0_1(IResolutionRoot kernel) { }

		internal IRepository<UserEntry> <Load>b__0_10(IResolutionRoot kernel) { }

		internal IRepository<UserParameterEntry> <Load>b__0_11(IResolutionRoot kernel) { }

		internal IRepository<UserParametersInfoEntry> <Load>b__0_12(IResolutionRoot kernel) { }

		internal IRepository<ABTestsProjectEntity> <Load>b__0_13(IResolutionRoot kernel) { }

		internal IRepository<ABTestsExperimentEntity> <Load>b__0_14(IResolutionRoot kernel) { }

		internal IRepository<ABTestsExperimentStateEntity> <Load>b__0_15(IResolutionRoot kernel) { }

		internal IRepository<RemoteConfigParameters> <Load>b__0_16(IResolutionRoot kernel) { }

		internal IRepository<DeviceIdentifiersEntry> <Load>b__0_2(IResolutionRoot kernel) { }

		internal IRepository<EventEntry> <Load>b__0_3(IResolutionRoot kernel) { }

		internal IRepository<LevelResourceEntry> <Load>b__0_4(IResolutionRoot kernel) { }

		internal IRepository<PackageEntry> <Load>b__0_5(IResolutionRoot kernel) { }

		internal IRepository<ProjectEntry> <Load>b__0_6(IResolutionRoot kernel) { }

		internal IRepository<SdkToolsEntry> <Load>b__0_7(IResolutionRoot kernel) { }

		internal IRepository<RealCurrencyPaymentMarkEntry> <Load>b__0_8(IResolutionRoot kernel) { }

		internal IRepository<TutorialStepMarkEntry> <Load>b__0_9(IResolutionRoot kernel) { }

	}


	public RepositoriesInjectModule() { }

	public virtual void Load() { }

}

