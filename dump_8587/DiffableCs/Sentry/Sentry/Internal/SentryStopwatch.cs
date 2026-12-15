namespace Sentry.Internal;

internal struct SentryStopwatch
{
	private static readonly double StopwatchTicksPerTimeSpanTick; //Field offset: 0x0
	private static readonly double StopwatchTicksPerNs; //Field offset: 0x8
	private long _startTimestamp; //Field offset: 0x0
	private DateTimeOffset _startDateTimeOffset; //Field offset: 0x8

	public DateTimeOffset CurrentDateTimeOffset
	{
		 get { } //Length: 172
	}

	public TimeSpan Elapsed
	{
		 get { } //Length: 219
	}

	public ulong ElapsedNanoseconds
	{
		 get { } //Length: 217
	}

	public DateTimeOffset StartDateTimeOffset
	{
		 get { } //Length: 11
	}

	private static SentryStopwatch() { }

	private long Diff() { }

	public DateTimeOffset get_CurrentDateTimeOffset() { }

	public TimeSpan get_Elapsed() { }

	public ulong get_ElapsedNanoseconds() { }

	public DateTimeOffset get_StartDateTimeOffset() { }

	public static SentryStopwatch StartNew() { }

}

