namespace Framework.Async.StateMachineRunner;

[Nullable(0)]
[NullableContext(1)]
public class StateMachineRunner : IStateMachineRunner, IDisposable
{
	private static readonly ConcurrentQueue<StateMachineRunner`1<TStateMachine>> _queue; //Field offset: 0x0
	[Nullable(2)]
	private TStateMachine _stateMachine; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Action <MoveNext>k__BackingField; //Field offset: 0x0

	public override Action MoveNext
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static StateMachineRunner`1() { }

	private StateMachineRunner`1() { }

	public static void Create(ref TStateMachine stateMachine, ref IStateMachineRunner runner) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public override Action get_MoveNext() { }

	private void Run() { }

}

