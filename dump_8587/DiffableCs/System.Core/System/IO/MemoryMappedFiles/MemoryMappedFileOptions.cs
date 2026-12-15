namespace System.IO.MemoryMappedFiles;

[Flags]
public enum MemoryMappedFileOptions : int
{
	None = 0,
	DelayAllocatePages = 67108864,
}

