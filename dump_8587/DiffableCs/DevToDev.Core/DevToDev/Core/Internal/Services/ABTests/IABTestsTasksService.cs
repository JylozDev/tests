namespace DevToDev.Core.Internal.Services.ABTests;

internal interface IABTestsTasksService
{

	public ICustomTimerTask ActivationTask
	{
		 get { } //Length: 0
	}

	public ICustomTimerTask ConfigTask
	{
		 get { } //Length: 0
	}

	public ICustomTimerTask get_ActivationTask() { }

	public ICustomTimerTask get_ConfigTask() { }

}

