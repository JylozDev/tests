namespace UnityEngine.Bindings;

[VisibleToOtherModules]
internal enum StaticAccessorType : int
{
	Dot = 0,
	Arrow = 1,
	DoubleColon = 2,
	ArrowWithDefaultReturnIfNull = 3,
}

