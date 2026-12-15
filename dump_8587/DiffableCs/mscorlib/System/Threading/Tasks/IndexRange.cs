namespace System.Threading.Tasks;

internal struct IndexRange
{
	internal long _nFromInclusive; //Field offset: 0x0
	internal long _nToExclusive; //Field offset: 0x8
	internal Box<Int64> _nSharedCurrentIndexOffset; //Field offset: 0x10
	internal int _bRangeFinished; //Field offset: 0x18

}

