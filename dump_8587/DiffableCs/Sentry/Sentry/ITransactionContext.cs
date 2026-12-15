namespace Sentry;

[NullableContext(1)]
public interface ITransactionContext : ITraceContext
{

	public Nullable<Boolean> IsParentSampled
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public TransactionNameSource NameSource
	{
		 get { } //Length: 0
	}

	public Nullable<Boolean> get_IsParentSampled() { }

	public string get_Name() { }

	public TransactionNameSource get_NameSource() { }

}

