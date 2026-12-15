namespace Models.Models.Ban;

public class BanModel
{
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x10
	private readonly IPrimitiveData<BanReasonDescription> _reason; //Field offset: 0x18

	public long EndTs
	{
		 get { } //Length: 70
	}

	public BanReasonDescription Reason
	{
		 get { } //Length: 181
	}

	public BanModel(IPrimitiveData<Int64> endTs, IPrimitiveData<BanReasonDescription> reason) { }

	public void Ban(long endTs, BanReasonDescription reason) { }

	public long get_EndTs() { }

	public BanReasonDescription get_Reason() { }

	public bool IsBanned(long now) { }

	private void Set(long endTs, BanReasonDescription reason) { }

	public void Unban() { }

}

