namespace Models.Replication.Serializer;

public static class InputsBufferTimesSerializer
{

	public static bool TryReadCount(IBinaryReadStream stream, out int count) { }

	public static bool TryReadInputBufferTime(IBinaryReadStream stream, out long inputTickIndex, out int inputBufferTime) { }

	public static void WriteCount(IBinaryWriteStream stream, int count) { }

	public static void WriteInputBufferTime(IBinaryWriteStream stream, long inputTickIndex, int inputBufferTime) { }

}

