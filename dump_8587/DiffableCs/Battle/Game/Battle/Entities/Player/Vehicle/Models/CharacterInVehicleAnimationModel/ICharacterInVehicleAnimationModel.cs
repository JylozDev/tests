namespace Game.Battle.Entities.Player.Vehicle.Models.CharacterInVehicleAnimationModel;

public interface ICharacterInVehicleAnimationModel
{

	public void OnUpdate() { }

	public void OnVehicleEnter(bool hasAnim) { }

	public void OnVehicleLeave() { }

}

