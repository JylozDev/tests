namespace Game.Global.Party;

public class PlayerMemberBattleDataModel : IMemberBattleDataModel
{
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x10
	private readonly PlayerBattleModel _playerBattleModel; //Field offset: 0x18

	public override int Armor
	{
		 get { } //Length: 50
	}

	public override ArrestStateDescription ArrestStateDescription
	{
		 get { } //Length: 41
	}

	public override long ArrestTs
	{
		 get { } //Length: 41
	}

	public override CharacterControllerStateDescription CharacterControllerState
	{
		 get { } //Length: 82
	}

	public override long EntityId
	{
		 get { } //Length: 27
	}

	public override InventoryItemDescription EquipArmorItem
	{
		 get { } //Length: 386
	}

	public override bool HasMark
	{
		 get { } //Length: 50
	}

	public override int Health
	{
		 get { } //Length: 50
	}

	public override int HideObjectEntityId
	{
		 get { } //Length: 50
	}

	public override long HoldingCellReleaseTs
	{
		 get { } //Length: 53
	}

	public override long ImmuneEndTs
	{
		 get { } //Length: 41
	}

	public override long InterruptArrestingTs
	{
		 get { } //Length: 41
	}

	public override int InVehicleEntityId
	{
		 get { } //Length: 41
	}

	public override bool IsCopRewardBoxEmpty
	{
		 get { } //Length: 82
	}

	public override bool IsImmunity
	{
		 get { } //Length: 41
	}

	public override bool IsInVehicle
	{
		 get { } //Length: 41
	}

	public override bool IsSurrendering
	{
		 get { } //Length: 41
	}

	public override long KnockoutEndTs
	{
		 get { } //Length: 41
	}

	public override KnockoutPhaseDescription KnockoutPhase
	{
		 get { } //Length: 263
	}

	public override Vector3 Mark
	{
		 get { } //Length: 194
	}

	public override Vector3 PingMark
	{
		 get { } //Length: 194
	}

	public override long PingMarkTs
	{
		 get { } //Length: 50
	}

	public override PingMarkTypeDescription PingMarkType
	{
		 get { } //Length: 50
	}

	public override PartyReadyCheckStatusDescription ReadyCheckBecomeRobberStatusDescription
	{
		 get { } //Length: 91
	}

	public override long ReviveEndTs
	{
		 get { } //Length: 41
	}

	public override PlayerRoleDescription Role
	{
		 get { } //Length: 82
	}

	public PlayerMemberBattleDataModel(BattleCharacterModel battleCharacterModel, PlayerBattleModel playerBattleModel) { }

	public override int get_Armor() { }

	public override ArrestStateDescription get_ArrestStateDescription() { }

	public override long get_ArrestTs() { }

	public override CharacterControllerStateDescription get_CharacterControllerState() { }

	public override long get_EntityId() { }

	public override InventoryItemDescription get_EquipArmorItem() { }

	public override bool get_HasMark() { }

	public override int get_Health() { }

	public override int get_HideObjectEntityId() { }

	public override long get_HoldingCellReleaseTs() { }

	public override long get_ImmuneEndTs() { }

	public override long get_InterruptArrestingTs() { }

	public override int get_InVehicleEntityId() { }

	public override bool get_IsCopRewardBoxEmpty() { }

	public override bool get_IsImmunity() { }

	public override bool get_IsInVehicle() { }

	public override bool get_IsSurrendering() { }

	public override long get_KnockoutEndTs() { }

	public override KnockoutPhaseDescription get_KnockoutPhase() { }

	public override Vector3 get_Mark() { }

	public override Vector3 get_PingMark() { }

	public override long get_PingMarkTs() { }

	public override PingMarkTypeDescription get_PingMarkType() { }

	public override PartyReadyCheckStatusDescription get_ReadyCheckBecomeRobberStatusDescription() { }

	public override long get_ReviveEndTs() { }

	public override PlayerRoleDescription get_Role() { }

}

