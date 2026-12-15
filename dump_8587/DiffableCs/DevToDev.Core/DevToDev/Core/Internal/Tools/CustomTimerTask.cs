namespace DevToDev.Core.Internal.Tools;

internal class CustomTimerTask : ICustomTimerTask
{
	private double delayInSeconds; //Field offset: 0x10
	private Nullable<Int64> startTimetamp; //Field offset: 0x18
	private Timer timer; //Field offset: 0x28
	private Action task; //Field offset: 0x30
	private bool isStopped; //Field offset: 0x38

	public override double DelayInSeconds
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public CustomTimerTask(double delayInSeconds) { }

	protected virtual void Finalize() { }

	public override double get_DelayInSeconds() { }

	public override bool IsTimeoutValid() { }

	public override void LaunchTask(Action task) { }

	private void OnTimerElapsed(object sender, ElapsedEventArgs e) { }

	public override void set_DelayInSeconds(double value) { }

	public override void StopTask() { }

}

