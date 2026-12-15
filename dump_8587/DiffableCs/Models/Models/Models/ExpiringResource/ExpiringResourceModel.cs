namespace Models.Models.ExpiringResource;

public class ExpiringResourceModel
{
	private readonly IPrimitiveData<Int64> _ts; //Field offset: 0x10
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <Description>k__BackingField; //Field offset: 0x20

	public ExpiringResourceDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long Ts
	{
		 get { } //Length: 70
	}

	public ExpiringResourceModel(IPrimitiveData<Int64> ts, IPrimitiveData<Int32> amount, ExpiringResourceDescription description) { }

	public bool Check(long now, int amount = 1) { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_Description() { }

	public long get_Ts() { }

	public int GetAmount(long now) { }

	public long GetNextAvailableTs(long now) { }

	public void IncAmount(long now, int amount = 1) { }

	public void Reset(long now) { }

}

