namespace System.Net.Sockets;

[Extension]
public static class SocketTaskExtensions
{

	[Extension]
	public static ValueTask<Int32> SendAsync(Socket socket, ReadOnlyMemory<Byte> buffer, SocketFlags socketFlags, CancellationToken cancellationToken = null) { }

}

