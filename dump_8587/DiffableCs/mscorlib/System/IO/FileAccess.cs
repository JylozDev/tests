namespace System.IO;

[Flags]
public enum FileAccess : int
{
	Read = 1,
	Write = 2,
	ReadWrite = 3,
}

