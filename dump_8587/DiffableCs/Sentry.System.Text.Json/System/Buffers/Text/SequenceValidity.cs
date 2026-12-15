namespace System.Buffers.Text;

internal enum SequenceValidity : int
{
	Empty = 0,
	WellFormed = 1,
	Incomplete = 2,
	Invalid = 3,
}

