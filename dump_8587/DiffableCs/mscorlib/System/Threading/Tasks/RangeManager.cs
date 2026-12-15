namespace System.Threading.Tasks;

internal class RangeManager
{
	internal readonly IndexRange[] _indexRanges; //Field offset: 0x10
	internal readonly bool _use32BitCurrentIndex; //Field offset: 0x18
	internal int _nCurrentIndexRangeToAssign; //Field offset: 0x1C
	internal long _nStep; //Field offset: 0x20

	internal RangeManager(long nFromInclusive, long nToExclusive, long nStep, int nNumExpectedWorkers) { }

	internal RangeWorker RegisterNewWorker() { }

}

