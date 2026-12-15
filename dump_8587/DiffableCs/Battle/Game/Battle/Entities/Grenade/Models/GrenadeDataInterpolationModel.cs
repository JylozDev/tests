namespace Game.Battle.Entities.Grenade.Models;

public class GrenadeDataInterpolationModel
{
	public Vector3 SourcePosition; //Field offset: 0x10
	public Vector3 SourceVelocity; //Field offset: 0x1C
	public long SourceTs; //Field offset: 0x28
	public bool IsSleeping; //Field offset: 0x30
	public bool IsTriggered; //Field offset: 0x31
	public bool IsStartSleeping; //Field offset: 0x32

	public GrenadeDataInterpolationModel() { }

}

