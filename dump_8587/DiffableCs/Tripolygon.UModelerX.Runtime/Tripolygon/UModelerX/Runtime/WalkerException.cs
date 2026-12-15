namespace Tripolygon.UModelerX.Runtime;

public class WalkerException : Exception
{
	public static Action<WalkerException> WalkerExceptionAction; //Field offset: 0x0
	public EdMesh excepteionMesh; //Field offset: 0x90

	public WalkerException(EdMesh excepteionMesh, string message) { }

}

