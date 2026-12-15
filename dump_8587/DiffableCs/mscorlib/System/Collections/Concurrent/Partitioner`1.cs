namespace System.Collections.Concurrent;

public abstract class Partitioner
{

	public override bool SupportsDynamicPartitions
	{
		 get { } //Length: 3
	}

	protected Partitioner`1() { }

	public override bool get_SupportsDynamicPartitions() { }

	public override IEnumerable<TSource> GetDynamicPartitions() { }

}

