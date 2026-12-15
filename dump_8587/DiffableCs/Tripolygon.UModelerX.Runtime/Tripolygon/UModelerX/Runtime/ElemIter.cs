namespace Tripolygon.UModelerX.Runtime;

public class ElemIter : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
{
	protected EdElemPool memPool; //Field offset: 0x10
	protected int currentID; //Field offset: 0x18

	public override int Current
	{
		 get { } //Length: 4
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 33
	}

	public ElemIter(EdElemPool inMemPool) { }

	public override int get_Current() { }

	public override IEnumerator<Int32> GetEnumerator() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	protected void StepToNextID() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override void System.IDisposable.Dispose() { }

}

