namespace DevToDev.Core.Internal.Storages.Entries;

internal sealed class RealCurrencyPaymentMarkEntry : DbModel
{

	public string OrderId
	{
		 get { } //Length: 63
		 set { } //Length: 136
	}

	public long ProjectId
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public RealCurrencyPaymentMarkEntry() { }

	public string get_OrderId() { }

	public long get_ProjectId() { }

	public void set_OrderId(string value) { }

	public void set_ProjectId(long value) { }

}

