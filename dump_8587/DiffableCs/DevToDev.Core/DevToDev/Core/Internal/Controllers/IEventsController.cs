namespace DevToDev.Core.Internal.Controllers;

internal interface IEventsController
{

	public Action<EventEntry> EventHandler
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void ClearFreezedEvent() { }

	public void FreezeEvent(EventEntry eventEntry) { }

	public Action<EventEntry> get_EventHandler() { }

	public bool IsReportSendingEnable() { }

	public void ProcessEvent(EventEntry eventEntry) { }

	public void RichEventObjects(EventEntry[] eventEntries) { }

	public void set_EventHandler(Action<EventEntry> value) { }

	public void SetExperimentMarker(ABTestsExperimentMarkerEntity experimentMarker) { }

	public void StartReportSending() { }

	public void StopReportSending() { }

}

