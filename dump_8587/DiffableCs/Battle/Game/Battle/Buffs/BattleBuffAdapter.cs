namespace Game.Battle.Buffs;

public class BattleBuffAdapter : IBuffAdapter
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly ChatRestrictionModel _chatRestrictionModel; //Field offset: 0x20
	private PlotSlotDescription _plotSlot; //Field offset: 0x28

	public BattleBuffAdapter(BattleModel battleModel, ChatRestrictionModel chatRestrictionModel) { }

	public static CodexBuffsDescription GetState(PlayerRoleDescription role) { }

	private bool InPlayerInsideEnemyPlot(PlayerEntityModel player) { }

	public override bool IsActiveBuff(CodexBuffsDescription codexBuffsDescription) { }

	private bool IsKnockout(BattleCharacterModel serverModel) { }

	private bool IsSellingCargoBonus(bool hasAuthority, RobberAuthorityModel robberAuthorityModel) { }

	private bool IsSellingItemBonus(bool hasAuthority, BattleCharacterModel battleCharacterModel) { }

}

