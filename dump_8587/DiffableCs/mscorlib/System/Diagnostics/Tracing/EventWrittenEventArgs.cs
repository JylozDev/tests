namespace System.Diagnostics.Tracing;

public class EventWrittenEventArgs : EventArgs
{
	[CompilerGenerated]
	private int <EventId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ReadOnlyCollection<Object> <Payload>k__BackingField; //Field offset: 0x18

	public int EventId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public ReadOnlyCollection<Object> Payload
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public int get_EventId() { }

	[CompilerGenerated]
	public ReadOnlyCollection<Object> get_Payload() { }

}

