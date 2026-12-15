namespace DevToDev.Core.Internal.Tools;

internal class Error
{
	private readonly string description; //Field offset: 0x10

	public Error(string description) { }

	public virtual string ToString() { }

}

