namespace Game.Battle.Player;

public class CharactersInVehiclesModelUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly CharacterInVehiclesModel _charactersInVehiclesModel; //Field offset: 0x18
	private readonly List<Int32> _removeIds; //Field offset: 0x20

	public CharactersInVehiclesModelUpdater(IBattleEntitiesModel battleEntitiesModel, CharacterInVehiclesModel charactersInVehiclesModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

