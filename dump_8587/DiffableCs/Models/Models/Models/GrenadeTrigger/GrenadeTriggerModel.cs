namespace Models.Models.GrenadeTrigger;

public class GrenadeTriggerModel
{
	private readonly IPrimitiveData<Boolean> _isTriggered; //Field offset: 0x10
	private long _triggerTs; //Field offset: 0x18

	public bool IsTriggered
	{
		 get { } //Length: 70
	}

	public long TriggerTs
	{
		 get { } //Length: 5
	}

	public GrenadeTriggerModel(IPrimitiveData<Boolean> isTriggered) { }

	public bool get_IsTriggered() { }

	public long get_TriggerTs() { }

	public void Trigger(long now) { }

}

