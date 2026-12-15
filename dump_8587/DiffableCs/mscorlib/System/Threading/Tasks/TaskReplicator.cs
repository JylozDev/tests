namespace System.Threading.Tasks;

internal class TaskReplicator
{
	private abstract class Replica
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Action<Object> <>9__4_0; //Field offset: 0x8
			public static Action<Object> <>9__7_0; //Field offset: 0x10

			private static <>c() { }

			public <>c() { }

			internal void <.ctor>b__4_0(object s) { }

			internal void <Execute>b__7_0(object s) { }

		}

		protected readonly TaskReplicator _replicator; //Field offset: 0x10
		protected readonly int _timeout; //Field offset: 0x18
		protected int _remainingConcurrency; //Field offset: 0x1C
		protected Task _pendingTask; //Field offset: 0x20

		protected Replica(TaskReplicator replicator, int maxConcurrency, int timeout) { }

		protected abstract void CreateNewReplica() { }

		public void Execute() { }

		protected abstract void ExecuteAction(out bool yieldedBeforeCompletion) { }

		public void Start() { }

		public void Wait() { }

	}

	private sealed class Replica : Replica
	{
		private readonly ReplicatableUserAction<TState> _action; //Field offset: 0x0
		private TState _state; //Field offset: 0x0

		public Replica`1(TaskReplicator replicator, int maxConcurrency, int timeout, ReplicatableUserAction<TState> action) { }

		protected virtual void CreateNewReplica() { }

		protected virtual void ExecuteAction(out bool yieldedBeforeCompletion) { }

	}

	internal sealed class ReplicatableUserAction : MulticastDelegate
	{

		public ReplicatableUserAction`1(object object, IntPtr method) { }

		public override void Invoke(ref TState replicaState, int timeout, out bool yieldedBeforeCompletion) { }

	}

	private readonly TaskScheduler _scheduler; //Field offset: 0x10
	private readonly bool _stopOnFirstFailure; //Field offset: 0x18
	private readonly ConcurrentQueue<Replica> _pendingReplicas; //Field offset: 0x20
	private ConcurrentQueue<Exception> _exceptions; //Field offset: 0x28
	private bool _stopReplicating; //Field offset: 0x30

	private TaskReplicator(ParallelOptions options, bool stopOnFirstFailure) { }

	private static int GenerateCooperativeMultitaskingTaskTimeout() { }

	public static void Run(ReplicatableUserAction<TState> action, ParallelOptions options, bool stopOnFirstFailure) { }

}

