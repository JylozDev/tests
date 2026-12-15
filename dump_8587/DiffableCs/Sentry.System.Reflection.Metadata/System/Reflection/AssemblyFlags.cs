namespace System.Reflection;

[Flags]
internal enum AssemblyFlags : int
{
	PublicKey = 1,
	Retargetable = 256,
	WindowsRuntime = 512,
	ContentTypeMask = 3584,
	DisableJitCompileOptimizer = 16384,
	EnableJitCompileTracking = 32768,
}

