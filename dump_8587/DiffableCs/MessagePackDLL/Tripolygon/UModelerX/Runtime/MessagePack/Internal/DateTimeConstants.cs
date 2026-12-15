namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal static class DateTimeConstants
{
	internal static readonly DateTime UnixEpoch; //Field offset: 0x0
	internal const long BclSecondsAtUnixEpoch = 62135596800; //Field offset: 0x0
	internal const int NanosecondsPerTick = 100; //Field offset: 0x0

	private static DateTimeConstants() { }

}

