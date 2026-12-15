namespace System.Threading.Tasks;

[EventSource(Name = "System.Threading.Tasks.Parallel.EventSource")]
internal sealed class ParallelEtwProvider : EventSource
{
	internal enum ForkJoinOperationType : int
	{
		ParallelInvoke = 1,
		ParallelFor = 2,
		ParallelForEach = 3,
	}

	internal class Tasks
	{
		public const EventTask Loop = 1; //Field offset: 0x0
		public const EventTask Invoke = 2; //Field offset: 0x0
		public const EventTask ForkJoin = 5; //Field offset: 0x0

	}

	public static readonly ParallelEtwProvider Log; //Field offset: 0x0

	private static ParallelEtwProvider() { }

	private ParallelEtwProvider() { }

	[Event(5, Level = EventLevel::Verbose (5), Task = 5, Opcode = EventOpcode::Start (1))]
	public void ParallelFork(int OriginatingTaskSchedulerID, int OriginatingTaskID, int ForkJoinContextID) { }

	[Event(6, Level = EventLevel::Verbose (5), Task = 5, Opcode = EventOpcode::Stop (2))]
	public void ParallelJoin(int OriginatingTaskSchedulerID, int OriginatingTaskID, int ForkJoinContextID) { }

	[Event(1, Level = EventLevel::Informational (4), Task = 1, Opcode = EventOpcode::Start (1))]
	public void ParallelLoopBegin(int OriginatingTaskSchedulerID, int OriginatingTaskID, int ForkJoinContextID, ForkJoinOperationType OperationType, long InclusiveFrom, long ExclusiveTo) { }

	[Event(2, Level = EventLevel::Informational (4), Task = 1, Opcode = EventOpcode::Stop (2))]
	public void ParallelLoopEnd(int OriginatingTaskSchedulerID, int OriginatingTaskID, int ForkJoinContextID, long TotalIterations) { }

}

