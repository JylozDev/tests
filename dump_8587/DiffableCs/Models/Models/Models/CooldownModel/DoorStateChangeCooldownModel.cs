namespace Models.Models.CooldownModel;

public class DoorStateChangeCooldownModel
{
	private readonly IPrimitiveData<Int64> _cooldownStartTs; //Field offset: 0x10
	private readonly DescriptionModel<LocationDoorBaseDescription> _description; //Field offset: 0x18

	private long CooldownDuration
	{
		private get { } //Length: 79
	}

	public long OverTs
	{
		 get { } //Length: 146
	}

	public long StartTs
	{
		 get { } //Length: 70
	}

	public DoorStateChangeCooldownModel(IPrimitiveData<Int64> cooldownStartTs, DescriptionModel<LocationDoorBaseDescription> description) { }

	public void Clear() { }

	private long get_CooldownDuration() { }

	public long get_OverTs() { }

	public long get_StartTs() { }

	public long GetElapsedTime(long now) { }

	public long GetLeftTime(long now) { }

	public bool InProcess(long now) { }

	public void Set(long now) { }

}

