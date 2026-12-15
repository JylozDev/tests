namespace System.Threading.Tasks;

internal struct RangeWorker
{
	internal readonly IndexRange[] _indexRanges; //Field offset: 0x0
	internal int _nCurrentIndexRange; //Field offset: 0x8
	internal long _nStep; //Field offset: 0x10
	internal long _nIncrementValue; //Field offset: 0x18
	internal readonly long _nMaxIncrementValue; //Field offset: 0x20
	internal readonly bool _use32BitCurrentIndex; //Field offset: 0x28

	internal bool IsInitialized
	{
		internal get { } //Length: 8
	}

	internal RangeWorker(IndexRange[] ranges, int nInitialRange, long nStep, bool use32BitCurrentIndex) { }

	internal bool FindNewWork(out long nFromInclusiveLocal, out long nToExclusiveLocal) { }

	internal bool FindNewWork32(out int nFromInclusiveLocal32, out int nToExclusiveLocal32) { }

	internal bool get_IsInitialized() { }

}

