namespace DevToDev.Core.Internal.Services.ABTests;

internal class ABTestsTasksService : IABTestsTasksService
{
	[CompilerGenerated]
	private readonly ICustomTimerTask <ConfigTask>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ICustomTimerTask <ActivationTask>k__BackingField; //Field offset: 0x18

	public override ICustomTimerTask ActivationTask
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override ICustomTimerTask ConfigTask
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ABTestsTasksService() { }

	[CompilerGenerated]
	public override ICustomTimerTask get_ActivationTask() { }

	[CompilerGenerated]
	public override ICustomTimerTask get_ConfigTask() { }

}

