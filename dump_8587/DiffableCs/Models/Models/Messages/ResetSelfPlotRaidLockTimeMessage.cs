namespace Models.Messages;

public class ResetSelfPlotRaidLockTimeMessage : Message
{
	private readonly IPrimitiveData<Int64> _ownerPublicId; //Field offset: 0x20

	public long OwnerPublicId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ResetSelfPlotRaidLockTimeMessage(long ownerEntityId) { }

	public ResetSelfPlotRaidLockTimeMessage() { }

	public long get_OwnerPublicId() { }

	public virtual string get_Type() { }

}

