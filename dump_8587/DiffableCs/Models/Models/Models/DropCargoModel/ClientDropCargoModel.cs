namespace Models.Models.DropCargoModel;

public class ClientDropCargoModel : DropCargoModel
{

	public ClientDropCargoModel(Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

	public virtual void Drop(CharacterCargoModel characterCargoModel, ITransformModel transformModel, CharacterControllerModel characterControllerModel) { }

	public virtual void DropForward(CharacterCargoModel characterCargoModel, ITransformModel transformModel, CharacterControllerModel characterControllerModel) { }

}

