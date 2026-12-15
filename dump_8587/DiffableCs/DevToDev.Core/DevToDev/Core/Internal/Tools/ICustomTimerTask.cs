namespace DevToDev.Core.Internal.Tools;

internal interface ICustomTimerTask
{

	public double DelayInSeconds
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public double get_DelayInSeconds() { }

	public bool IsTimeoutValid() { }

	public void LaunchTask(Action action) { }

	public void set_DelayInSeconds(double value) { }

	public void StopTask() { }

}

