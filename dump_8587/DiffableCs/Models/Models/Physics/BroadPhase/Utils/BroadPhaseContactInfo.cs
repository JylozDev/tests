namespace Models.Physics.BroadPhase.Utils;

public class BroadPhaseContactInfo
{
	public bool IsShouldContact; //Field offset: 0x10
	public bool IsTriggerContact; //Field offset: 0x11
	public bool UsePCM; //Field offset: 0x12

	public BroadPhaseContactInfo() { }

	public void Clear() { }

}

