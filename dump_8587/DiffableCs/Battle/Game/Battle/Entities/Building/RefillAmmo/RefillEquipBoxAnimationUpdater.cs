namespace Game.Battle.Entities.Building.RefillAmmo;

public class RefillEquipBoxAnimationUpdater : IStoppedUpdater
{
	private readonly InteractableObjectOpenedModel _interactableObjectOpenedModel; //Field offset: 0x10
	private readonly RefillAmmoView _refillAmmoView; //Field offset: 0x18

	public RefillEquipBoxAnimationUpdater(InteractableObjectOpenedModel interactableObjectOpenedModel, RefillAmmoView refillAmmoView) { }

	public override void Stop() { }

	public override void Update() { }

}

