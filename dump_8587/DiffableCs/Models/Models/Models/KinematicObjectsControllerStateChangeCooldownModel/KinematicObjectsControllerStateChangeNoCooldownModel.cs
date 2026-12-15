namespace Models.Models.KinematicObjectsControllerStateChangeCooldownModel;

public class KinematicObjectsControllerStateChangeNoCooldownModel : IKinematicObjectsControllerStateChangeCooldownModel
{

	public KinematicObjectsControllerStateChangeNoCooldownModel() { }

	public override void Clear() { }

	public override bool IsActive(long now) { }

	public override void SetCooldown(long now) { }

}

