namespace Game.Battle.Entities.Grenade.Models;

public class ClientGrenadeTriggerModel
{
	public bool HasLastState; //Field offset: 0x10
	public bool LastTriggeredState; //Field offset: 0x11
	public bool IsTriggered; //Field offset: 0x12
	public long TriggerTs; //Field offset: 0x18

	public ClientGrenadeTriggerModel() { }

}

