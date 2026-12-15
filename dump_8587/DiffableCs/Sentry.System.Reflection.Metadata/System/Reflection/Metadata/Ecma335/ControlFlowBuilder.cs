namespace System.Reflection.Metadata.Ecma335;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ControlFlowBuilder
{
	[IsReadOnly]
	[NullableContext(0)]
	public struct BranchInfo
	{
		internal readonly int ILOffset; //Field offset: 0x0
		internal readonly LabelHandle Label; //Field offset: 0x4
		private readonly byte _opCode; //Field offset: 0x8

		internal ILOpCode OpCode
		{
			internal get { } //Length: 5
		}

		internal BranchInfo(int ilOffset, LabelHandle label, ILOpCode opCode) { }

		internal ILOpCode get_OpCode() { }

		[NullableContext(1)]
		internal int GetBranchDistance(Builder<Int32> labels, ILOpCode branchOpCode, int branchILOffset, bool isShortBranch) { }

	}

	[IsReadOnly]
	[NullableContext(0)]
	public struct ExceptionHandlerInfo
	{
		public readonly ExceptionRegionKind Kind; //Field offset: 0x0
		public readonly LabelHandle TryStart; //Field offset: 0x4
		public readonly LabelHandle TryEnd; //Field offset: 0x8
		public readonly LabelHandle HandlerStart; //Field offset: 0xC
		public readonly LabelHandle HandlerEnd; //Field offset: 0x10
		public readonly LabelHandle FilterStart; //Field offset: 0x14
		public readonly EntityHandle CatchType; //Field offset: 0x18

		public ExceptionHandlerInfo(ExceptionRegionKind kind, LabelHandle tryStart, LabelHandle tryEnd, LabelHandle handlerStart, LabelHandle handlerEnd, LabelHandle filterStart, EntityHandle catchType) { }

	}

	private readonly Builder<BranchInfo> _branches; //Field offset: 0x10
	private readonly Builder<Int32> _labels; //Field offset: 0x18
	private Builder<ExceptionHandlerInfo> _lazyExceptionHandlers; //Field offset: 0x20

	internal int BranchCount
	{
		internal get { } //Length: 60
	}

	internal IEnumerable<BranchInfo> Branches
	{
		internal get { } //Length: 5
	}

	internal int ExceptionHandlerCount
	{
		internal get { } //Length: 61
	}

	internal IEnumerable<Int32> Labels
	{
		internal get { } //Length: 5
	}

	public ControlFlowBuilder() { }

	internal void AddBranch(int ilOffset, LabelHandle label, ILOpCode opCode) { }

	public void AddCatchRegion(LabelHandle tryStart, LabelHandle tryEnd, LabelHandle handlerStart, LabelHandle handlerEnd, EntityHandle catchType) { }

	private void AddExceptionRegion(ExceptionRegionKind kind, LabelHandle tryStart, LabelHandle tryEnd, LabelHandle handlerStart, LabelHandle handlerEnd, LabelHandle filterStart = null, EntityHandle catchType = null) { }

	public void AddFaultRegion(LabelHandle tryStart, LabelHandle tryEnd, LabelHandle handlerStart, LabelHandle handlerEnd) { }

	public void AddFilterRegion(LabelHandle tryStart, LabelHandle tryEnd, LabelHandle handlerStart, LabelHandle handlerEnd, LabelHandle filterStart) { }

	public void AddFinallyRegion(LabelHandle tryStart, LabelHandle tryEnd, LabelHandle handlerStart, LabelHandle handlerEnd) { }

	internal LabelHandle AddLabel() { }

	internal void Clear() { }

	internal void CopyCodeAndFixupBranches(BlobBuilder srcBuilder, BlobBuilder dstBuilder) { }

	internal int get_BranchCount() { }

	internal IEnumerable<BranchInfo> get_Branches() { }

	internal int get_ExceptionHandlerCount() { }

	internal IEnumerable<Int32> get_Labels() { }

	private int GetLabelOffsetChecked(LabelHandle label) { }

	private bool HasSmallExceptionRegions() { }

	internal void MarkLabel(int ilOffset, LabelHandle label) { }

	internal void SerializeExceptionTable(BlobBuilder builder) { }

	private void ValidateLabel(LabelHandle label, string parameterName) { }

}

