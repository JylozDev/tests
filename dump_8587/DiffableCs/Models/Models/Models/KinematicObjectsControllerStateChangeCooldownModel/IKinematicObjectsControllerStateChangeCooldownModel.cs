namespace Models.Models.KinematicObjectsControllerStateChangeCooldownModel;

public interface IKinematicObjectsControllerStateChangeCooldownModel
{

	public void Clear() { }

	public bool IsActive(long now) { }

	public void SetCooldown(long now) { }

}

