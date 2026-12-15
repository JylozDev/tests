namespace Models.Models.DropCargoModel;

public abstract class DropCargoModel : IDropCargoModel
{
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x10

	protected DropCargoModel(Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

	public override void Drop(int characterId) { }

	public override void Drop(BattleCharacterModel battleCharacterModel) { }

	public abstract void Drop(CharacterCargoModel characterCargoModel, ITransformModel transformModel, CharacterControllerModel characterControllerModel) { }

	public abstract void DropForward(CharacterCargoModel characterCargoModel, ITransformModel transformModel, CharacterControllerModel characterControllerModel) { }

}

