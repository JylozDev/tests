namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(1)]
public abstract class PolyPathBase : IEnumerable
{
	[Nullable(0)]
	private class NodeEnumerator : IEnumerator
	{
		private int position; //Field offset: 0x10
		private readonly List<PolyPathBase> _nodes; //Field offset: 0x18

		public override object Current
		{
			 get { } //Length: 158
		}

		public NodeEnumerator(List<PolyPathBase> nodes) { }

		public override object get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

	}

	[Nullable(2)]
	internal PolyPathBase _parent; //Field offset: 0x10
	internal List<PolyPathBase> _childs; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 60
	}

	public bool IsHole
	{
		 get { } //Length: 39
	}

	public int Level
	{
		 get { } //Length: 28
	}

	[NullableContext(2)]
	public PolyPathBase(PolyPathBase parent = null) { }

	public abstract PolyPathBase AddChild(Path64 p) { }

	public void Clear() { }

	public int get_Count() { }

	public bool get_IsHole() { }

	public int get_Level() { }

	public override IEnumerator GetEnumerator() { }

	private bool GetIsHole() { }

	private int GetLevel() { }

	public virtual string ToString() { }

	internal string ToStringInternal(int idx, int level) { }

}

