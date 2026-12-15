namespace System.Threading.Tasks;

public class ParallelOptions
{
	private TaskScheduler _scheduler; //Field offset: 0x10
	private int _maxDegreeOfParallelism; //Field offset: 0x18
	private CancellationToken _cancellationToken; //Field offset: 0x20

	public CancellationToken CancellationToken
	{
		 get { } //Length: 5
	}

	internal int EffectiveMaxConcurrencyLevel
	{
		internal get { } //Length: 222
	}

	internal TaskScheduler EffectiveTaskScheduler
	{
		internal get { } //Length: 87
	}

	public int MaxDegreeOfParallelism
	{
		 get { } //Length: 4
		 set { } //Length: 103
	}

	public TaskScheduler TaskScheduler
	{
		 get { } //Length: 5
	}

	public ParallelOptions() { }

	public CancellationToken get_CancellationToken() { }

	internal int get_EffectiveMaxConcurrencyLevel() { }

	internal TaskScheduler get_EffectiveTaskScheduler() { }

	public int get_MaxDegreeOfParallelism() { }

	public TaskScheduler get_TaskScheduler() { }

	public void set_MaxDegreeOfParallelism(int value) { }

}

