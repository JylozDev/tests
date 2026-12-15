namespace Models.Models.KinematicObjectsControllerStateChangeCooldownModel;

public class KinematicObjectsControllerStateChangeCooldownModel : IKinematicObjectsControllerStateChangeCooldownModel
{
	private readonly IPrimitiveData<Int64> _cooldownOverTs; //Field offset: 0x10
	private readonly long _cooldownDuration; //Field offset: 0x18

	public KinematicObjectsControllerStateChangeCooldownModel(IPrimitiveData<Int64> cooldownOverTs, long cooldownDuration) { }

	public override void Clear() { }

	public override bool IsActive(long now) { }

	public override void SetCooldown(long now) { }

}

