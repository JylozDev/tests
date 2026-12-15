namespace Mono.Btls;

[Flags]
internal enum MonoBtlsSslRenegotiateMode : int
{
	NEVER = 0,
	ONCE = 1,
	FREELY = 2,
	IGNORE = 3,
}

