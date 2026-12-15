namespace Models.References;

public static class TimeDescription
{
	public const long Millisecond = 1; //Field offset: 0x0
	public const long Second = 1000; //Field offset: 0x0
	public const long Minute = 60000; //Field offset: 0x0
	public const long Hour = 3600000; //Field offset: 0x0
	public const long Day = 86400000; //Field offset: 0x0
	public const long Week = 604800000; //Field offset: 0x0
	public const long Monday = 0; //Field offset: 0x0
	public const long Tuesday = 86400000; //Field offset: 0x0
	public const long Wednesday = 172800000; //Field offset: 0x0
	public const long Thursday = 259200000; //Field offset: 0x0
	public const long Friday = 345600000; //Field offset: 0x0
	public const long Saturday = 432000000; //Field offset: 0x0
	public const long Sunday = 518400000; //Field offset: 0x0
	private static readonly TimeSpan _gmt3Offset; //Field offset: 0x0

	private static TimeDescription() { }

	public static long GetTs(int year = 1970, int month = 1, int day = 1, int hour = 0, int minute = 0, int second = 0, int millisecond = 0, TimeSpan offset = null) { }

	public static long GetTsGmt3(int year = 1970, int month = 1, int day = 1, int hour = 0, int minute = 0, int second = 0, int millisecond = 0) { }

}

