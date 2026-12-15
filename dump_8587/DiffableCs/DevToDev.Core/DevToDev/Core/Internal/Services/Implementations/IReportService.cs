namespace DevToDev.Core.Internal.Services.Implementations;

internal interface IReportService : IReleasable
{

	public event Func<Boolean, Task> OnReportSend
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnReportSend(Func<Boolean, Task> value) { }

	[CompilerGenerated]
	public void remove_OnReportSend(Func<Boolean, Task> value) { }

	public void RemoveAllReports() { }

	public void SendBufferedEvents() { }

	public void SendFlashEvent(IEventEntity eventEntity) { }

}

