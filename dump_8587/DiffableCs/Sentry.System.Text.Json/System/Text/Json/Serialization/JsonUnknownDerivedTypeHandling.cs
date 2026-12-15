namespace System.Text.Json.Serialization;

internal enum JsonUnknownDerivedTypeHandling : int
{
	FailSerialization = 0,
	FallBackToBaseType = 1,
	FallBackToNearestAncestor = 2,
}

