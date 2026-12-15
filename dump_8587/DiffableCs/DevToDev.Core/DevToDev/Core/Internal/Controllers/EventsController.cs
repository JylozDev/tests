namespace DevToDev.Core.Internal.Controllers;

internal class EventsController : IEventsController
{
	private bool sendingStatus; //Field offset: 0x10
	private ABTestsExperimentMarkerEntity marker; //Field offset: 0x18
	private Nullable<Int64> freezedEventId; //Field offset: 0x20
	[CompilerGenerated]
	private Action<EventEntry> <EventHandler>k__BackingField; //Field offset: 0x30

	public override Action<EventEntry> EventHandler
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public EventsController() { }

	[CompilerGenerated]
	private bool <RichEventObjects>b__11_0(EventEntry x) { }

	public override void ClearFreezedEvent() { }

	public override void FreezeEvent(EventEntry eventEntry) { }

	[CompilerGenerated]
	public override Action<EventEntry> get_EventHandler() { }

	public override bool IsReportSendingEnable() { }

	public override void ProcessEvent(EventEntry eventEntry) { }

	public override void RichEventObjects(EventEntry[] eventEntries) { }

	[CompilerGenerated]
	public override void set_EventHandler(Action<EventEntry> value) { }

	public override void SetExperimentMarker(ABTestsExperimentMarkerEntity experimentMarker) { }

	public override void StartReportSending() { }

	public override void StopReportSending() { }

}

