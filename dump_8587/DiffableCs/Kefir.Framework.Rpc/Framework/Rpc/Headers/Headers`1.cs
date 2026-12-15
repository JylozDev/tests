namespace Framework.Rpc.Headers;

public abstract class Headers : IHeaders<TDestination>
{
	private byte _count; //Field offset: 0x0

	private override byte Framework.Rpc.Headers.IHeaders<TDestination>.Count
	{
		private get { } //Length: 5
	}

	protected Headers`1() { }

	private override byte Framework.Rpc.Headers.IHeaders<TDestination>.get_Count() { }

	protected byte GetNextIndex() { }

}

