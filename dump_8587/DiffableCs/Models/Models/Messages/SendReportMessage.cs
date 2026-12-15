namespace Models.Messages;

public class SendReportMessage : Message
{
	private readonly IPrimitiveData<Int64> _publicId; //Field offset: 0x20
	private readonly IPrimitiveData<ReportReasonDescription> _reason; //Field offset: 0x28

	public long PublicId
	{
		 get { } //Length: 70
	}

	public ReportReasonDescription Reason
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SendReportMessage(long publicId, ReportReasonDescription reason) { }

	public SendReportMessage() { }

	public long get_PublicId() { }

	public ReportReasonDescription get_Reason() { }

	public virtual string get_Type() { }

}

