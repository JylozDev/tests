namespace Game.Battle;

public class BattleCloseScreenOnKnockedOutUpdater : IUpdater
{
	private readonly ScreenModel _screenModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18

	public BattleCloseScreenOnKnockedOutUpdater(ScreenModel screenModel, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

