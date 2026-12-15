namespace Models.Models.DropCargoModel;

public interface IDropCargoModel
{

	public void Drop(int characterId) { }

	public void Drop(BattleCharacterModel battleCharacterModel) { }

	public void Drop(CharacterCargoModel characterCargoModel, ITransformModel transformModel, CharacterControllerModel characterControllerModel) { }

	public void DropForward(CharacterCargoModel characterCargoModel, ITransformModel transformModel, CharacterControllerModel characterControllerModel) { }

}

