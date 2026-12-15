namespace System.Text.Json.Serialization;

public enum JsonUnknownDerivedTypeHandling : int
{
	FailSerialization = 0,
	FallBackToBaseType = 1,
	FallBackToNearestAncestor = 2,
}

