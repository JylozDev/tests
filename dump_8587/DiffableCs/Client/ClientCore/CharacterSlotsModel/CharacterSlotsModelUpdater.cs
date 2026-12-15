namespace ClientCore.CharacterSlotsModel;

public class CharacterSlotsModelUpdater : IClientUpdater
{
	private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel; //Field offset: 0x10
	private readonly ClientCharacterSlotsModel _characterSlotsModel; //Field offset: 0x18

	public CharacterSlotsModelUpdater(BattleCharacterSlotsModel battleCharacterSlotsModel, ClientCharacterSlotsModel characterSlotsModel) { }

	public override void Update() { }

}

