namespace System.Reflection.Metadata;

[Extension]
internal static class ILOpCodeExtensions
{

	[Extension]
	public static int GetBranchOperandSize(ILOpCode opCode) { }

	[Extension]
	public static ILOpCode GetLongBranch(ILOpCode opCode) { }

	[Extension]
	public static ILOpCode GetShortBranch(ILOpCode opCode) { }

	[Extension]
	public static bool IsBranch(ILOpCode opCode) { }

}

