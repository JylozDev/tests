namespace System.Xml;

public enum ReadState : int
{
	Initial = 0,
	Interactive = 1,
	Error = 2,
	EndOfFile = 3,
	Closed = 4,
}

