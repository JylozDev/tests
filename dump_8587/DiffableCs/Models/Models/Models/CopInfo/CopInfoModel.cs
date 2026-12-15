namespace Models.Models.CopInfo;

public class CopInfoModel
{
	private readonly IPrimitiveData<Int32> _arrestedBagTrigger; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _changeRoleCooldownEndTs; //Field offset: 0x18

	public private int ArrestedBagTrigger
	{
		 get { } //Length: 70
		private set { } //Length: 87
	}

	public long ChangeRoleCooldownEndTs
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public CopInfoModel(CopInfoData data) { }

	public int get_ArrestedBagTrigger() { }

	public long get_ChangeRoleCooldownEndTs() { }

	public bool HasCooldown(long now) { }

	private void set_ArrestedBagTrigger(int value) { }

	public void set_ChangeRoleCooldownEndTs(long value) { }

	public void UpdateArrestedBagTrigger() { }

}

