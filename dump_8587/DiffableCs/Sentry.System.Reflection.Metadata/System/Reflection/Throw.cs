namespace System.Reflection;

[Nullable(0)]
[NullableContext(1)]
internal static class Throw
{

	[DoesNotReturn]
	internal static void ArgumentEmptyArray(string parameterName) { }

	[DoesNotReturn]
	internal static void ArgumentEmptyString(string parameterName) { }

	[DoesNotReturn]
	internal static void ArgumentNull(string parameterName) { }

	[DoesNotReturn]
	internal static void ArgumentOutOfRange(string parameterName, string message) { }

	[DoesNotReturn]
	internal static void ArgumentOutOfRange(string parameterName) { }

	[DoesNotReturn]
	internal static void BlobTooLarge(string parameterName) { }

	[DoesNotReturn]
	internal static void BuilderArgumentNull() { }

	[DoesNotReturn]
	internal static void ControlFlowBuilderNotAvailable() { }

	[DoesNotReturn]
	internal static void EntityOrUserStringHandleRequired() { }

	[DoesNotReturn]
	internal static void HeapHandleRequired() { }

	[DoesNotReturn]
	internal static void HeapSizeLimitExceeded(HeapIndex heap) { }

	[DoesNotReturn]
	internal static void ImageTooSmall() { }

	[DoesNotReturn]
	internal static void ImageTooSmallOrContainsInvalidOffsetOrCount() { }

	[DoesNotReturn]
	internal static void IndexOutOfRange() { }

	[DoesNotReturn]
	internal static void InvalidArgument(string message, string parameterName) { }

	[DoesNotReturn]
	internal static Exception InvalidArgument_Handle(string parameterName) { }

	[DoesNotReturn]
	internal static void InvalidArgument_OffsetForVirtualHeapHandle() { }

	[DoesNotReturn]
	internal static Exception InvalidArgument_UnexpectedHandleKind(HandleKind kind) { }

	[DoesNotReturn]
	internal static void InvalidCast() { }

	[DoesNotReturn]
	internal static void InvalidCodedIndex() { }

	[DoesNotReturn]
	internal static void InvalidCompressedInteger() { }

	[DoesNotReturn]
	internal static void InvalidHandle() { }

	[DoesNotReturn]
	internal static void InvalidOperation(string message) { }

	[DoesNotReturn]
	internal static void InvalidOperation_LabelNotMarked(int id) { }

	[DoesNotReturn]
	internal static void InvalidOperation_PEImageNotAvailable() { }

	[DoesNotReturn]
	internal static void InvalidOperation_TableNotSorted(TableIndex tableIndex) { }

	[DoesNotReturn]
	internal static void InvalidOperationBuilderAlreadyLinked() { }

	[DoesNotReturn]
	internal static void InvalidSerializedString() { }

	[DoesNotReturn]
	internal static void InvalidToken() { }

	[DoesNotReturn]
	internal static void LabelDoesntBelongToBuilder(string parameterName) { }

	[DoesNotReturn]
	internal static void OutOfBounds() { }

	[DoesNotReturn]
	internal static void PEReaderDisposed() { }

	[DoesNotReturn]
	internal static void ReferenceOverflow() { }

	[DoesNotReturn]
	internal static void SequencePointValueOutOfRange() { }

	[DoesNotReturn]
	internal static void SignatureNotVarArg() { }

	[DoesNotReturn]
	internal static void TableIndexOutOfRange() { }

	[DoesNotReturn]
	internal static void TableNotSorted(TableIndex tableIndex) { }

	[DoesNotReturn]
	internal static void TooManySubnamespaces() { }

	[DoesNotReturn]
	internal static void ValueArgumentNull() { }

	[DoesNotReturn]
	internal static void ValueArgumentOutOfRange() { }

	[DoesNotReturn]
	internal static void ValueOverflow() { }

	[DoesNotReturn]
	internal static void WriteOutOfBounds() { }

}

