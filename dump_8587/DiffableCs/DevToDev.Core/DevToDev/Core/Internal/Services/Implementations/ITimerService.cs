namespace DevToDev.Core.Internal.Services.Implementations;

internal interface ITimerService : IReleasable
{

	public event Func<Task> OnActivityTimerTick
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<Task> OnAliveTimerTick
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<Task> OnCurrencyAccrualTimerTick
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<Task> OnRequestTimerTick
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsEnable
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnActivityTimerTick(Func<Task> value) { }

	[CompilerGenerated]
	public void add_OnAliveTimerTick(Func<Task> value) { }

	[CompilerGenerated]
	public void add_OnCurrencyAccrualTimerTick(Func<Task> value) { }

	[CompilerGenerated]
	public void add_OnRequestTimerTick(Func<Task> value) { }

	public bool get_IsEnable() { }

	[CompilerGenerated]
	public void remove_OnActivityTimerTick(Func<Task> value) { }

	[CompilerGenerated]
	public void remove_OnAliveTimerTick(Func<Task> value) { }

	[CompilerGenerated]
	public void remove_OnCurrencyAccrualTimerTick(Func<Task> value) { }

	[CompilerGenerated]
	public void remove_OnRequestTimerTick(Func<Task> value) { }

	public void ResetActivityTimer() { }

	public void ResetAliveTimer() { }

	public void ResetAllTimers() { }

	public void ResetCurrencyAccrualsTimer() { }

	public void ResetRequestTimer() { }

	public void StartAllTimers() { }

	public void StopAllTimers() { }

	public void UpdateTimersConfiguration() { }

}

