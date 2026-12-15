namespace Game.Battle.EntityModel.Player.Debug;

public class DebugPlayerInventoryUpdater : IUpdater
{
	private const float _startX = 0; //Field offset: 0x0
	private const float _startY = 60; //Field offset: 0x0
	private const float _equipOffsetX = 2,1; //Field offset: 0x0
	private const float _pocketsOffsetX = 2,5; //Field offset: 0x0
	private const float _pocketsOffsetY = 0; //Field offset: 0x0
	private const float _cellSize = 0,3333333; //Field offset: 0x0
	private const float _inCellPadding = 0,05; //Field offset: 0x0
	private const float _duration = 0,1; //Field offset: 0x0
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x10

	public DebugPlayerInventoryUpdater(BattleCharacterModel battleCharacterModel, GameObject parentGO) { }

	private void DrawEquip() { }

	private void DrawInventory() { }

	private void DrawPockets() { }

	public override void Update() { }

}

