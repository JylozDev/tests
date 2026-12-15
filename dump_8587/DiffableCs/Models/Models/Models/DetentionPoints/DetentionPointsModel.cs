namespace Models.Models.DetentionPoints;

public class DetentionPointsModel
{
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _detentionPointDecreaseTs; //Field offset: 0x18
	[CompilerGenerated]
	private long <LastKnockdownPointsTs>k__BackingField; //Field offset: 0x20

	public int Amount
	{
		 get { } //Length: 70
		 set { } //Length: 71
	}

	public long DetentionPointDecreaseTs
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public long LastKnockdownPointsTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public DetentionPointsModel(IPrimitiveData<Int32> amount, IPrimitiveData<Int64> detentionPointDecreaseTs) { }

	public int get_Amount() { }

	public long get_DetentionPointDecreaseTs() { }

	[CompilerGenerated]
	public long get_LastKnockdownPointsTs() { }

	public void set_Amount(int value) { }

	public void set_DetentionPointDecreaseTs(long value) { }

	[CompilerGenerated]
	public void set_LastKnockdownPointsTs(long value) { }

}

