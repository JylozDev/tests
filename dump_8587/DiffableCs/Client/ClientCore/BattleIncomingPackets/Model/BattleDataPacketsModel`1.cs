namespace ClientCore.BattleIncomingPackets.Model;

public class BattleDataPacketsModel : IBattleDataPacketsModel<T>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<RequestNode<T>> <>9__13_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal RequestNode<T> <.ctor>b__13_0() { }

	}

	private class RequestNode
	{
		public T Item; //Field offset: 0x0
		public long Tick; //Field offset: 0x0
		public readonly HashSet<Int64> NextNodes; //Field offset: 0x0
		public RequestNode<T> ParentNode; //Field offset: 0x0
		public bool IsReachable; //Field offset: 0x0

		public RequestNode() { }

		public void Reset() { }

	}

	private readonly IPool<RequestNode<T>> _requestNodesPool; //Field offset: 0x0
	private readonly HashSet<Int64> _leaves; //Field offset: 0x0
	private readonly Dictionary<Int64, RequestNode<T>> _nodes; //Field offset: 0x0
	private readonly List<Int64> _toRemove; //Field offset: 0x0

	public BattleDataPacketsModel`1() { }

	public override void AddDiff(long currentTick, T item, long fromTick, long toTick) { }

	public override void AddWhole(T item, long tick) { }

	public override void CleanUp(long currentTick) { }

	private RequestNode<T> CreateNode(long tick) { }

	public override void GetPackets(List<T> result) { }

	private void RemoveNextNodes(RequestNode<T> node) { }

	private void RemovePreviousNodes(RequestNode<T> node) { }

	private void SetReachable(RequestNode<T> node) { }

}

