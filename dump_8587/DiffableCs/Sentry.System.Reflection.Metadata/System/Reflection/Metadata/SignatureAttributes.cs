namespace System.Reflection.Metadata;

[Flags]
internal enum SignatureAttributes : byte
{
	None = 0,
	Generic = 16,
	Instance = 32,
	ExplicitThis = 64,
}

