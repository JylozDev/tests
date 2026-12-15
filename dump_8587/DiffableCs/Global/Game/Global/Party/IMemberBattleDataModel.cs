namespace Game.Global.Party;

public interface IMemberBattleDataModel
{

	public int Armor
	{
		 get { } //Length: 0
	}

	public ArrestStateDescription ArrestStateDescription
	{
		 get { } //Length: 0
	}

	public long ArrestTs
	{
		 get { } //Length: 0
	}

	public CharacterControllerStateDescription CharacterControllerState
	{
		 get { } //Length: 0
	}

	public long EntityId
	{
		 get { } //Length: 0
	}

	public InventoryItemDescription EquipArmorItem
	{
		 get { } //Length: 0
	}

	public bool HasMark
	{
		 get { } //Length: 0
	}

	public int Health
	{
		 get { } //Length: 0
	}

	public int HideObjectEntityId
	{
		 get { } //Length: 0
	}

	public long HoldingCellReleaseTs
	{
		 get { } //Length: 0
	}

	public long ImmuneEndTs
	{
		 get { } //Length: 0
	}

	public long InterruptArrestingTs
	{
		 get { } //Length: 0
	}

	public int InVehicleEntityId
	{
		 get { } //Length: 0
	}

	public bool IsArrest
	{
		 get { } //Length: 94
	}

	public bool IsArrested
	{
		 get { } //Length: 169
	}

	public bool IsArresting
	{
		 get { } //Length: 304
	}

	public bool IsCopRewardBoxEmpty
	{
		 get { } //Length: 0
	}

	public bool IsDetained
	{
		 get { } //Length: 138
	}

	public bool IsHandcuff
	{
		 get { } //Length: 169
	}

	public bool IsImmunity
	{
		 get { } //Length: 0
	}

	public bool IsInterruptArresting
	{
		 get { } //Length: 119
	}

	public bool IsInVehicle
	{
		 get { } //Length: 0
	}

	public bool IsKnockout
	{
		 get { } //Length: 266
	}

	public bool IsRevive
	{
		 get { } //Length: 119
	}

	public bool IsSurrendering
	{
		 get { } //Length: 0
	}

	public bool IsSwimming
	{
		 get { } //Length: 169
	}

	public long KnockoutEndTs
	{
		 get { } //Length: 0
	}

	public KnockoutPhaseDescription KnockoutPhase
	{
		 get { } //Length: 0
	}

	public Vector3 Mark
	{
		 get { } //Length: 0
	}

	public Vector3 PingMark
	{
		 get { } //Length: 0
	}

	public long PingMarkTs
	{
		 get { } //Length: 0
	}

	public PingMarkTypeDescription PingMarkType
	{
		 get { } //Length: 0
	}

	public PartyReadyCheckStatusDescription ReadyCheckBecomeRobberStatusDescription
	{
		 get { } //Length: 0
	}

	public long ReviveEndTs
	{
		 get { } //Length: 0
	}

	public PlayerRoleDescription Role
	{
		 get { } //Length: 0
	}

	public int get_Armor() { }

	public ArrestStateDescription get_ArrestStateDescription() { }

	public long get_ArrestTs() { }

	public CharacterControllerStateDescription get_CharacterControllerState() { }

	public long get_EntityId() { }

	public InventoryItemDescription get_EquipArmorItem() { }

	public bool get_HasMark() { }

	public int get_Health() { }

	public int get_HideObjectEntityId() { }

	public long get_HoldingCellReleaseTs() { }

	public long get_ImmuneEndTs() { }

	public long get_InterruptArrestingTs() { }

	public int get_InVehicleEntityId() { }

	public bool get_IsArrest() { }

	public bool get_IsArrested() { }

	public bool get_IsArresting() { }

	public bool get_IsCopRewardBoxEmpty() { }

	public bool get_IsDetained() { }

	public bool get_IsHandcuff() { }

	public bool get_IsImmunity() { }

	public bool get_IsInterruptArresting() { }

	public bool get_IsInVehicle() { }

	public bool get_IsKnockout() { }

	public bool get_IsRevive() { }

	public bool get_IsSurrendering() { }

	public bool get_IsSwimming() { }

	public long get_KnockoutEndTs() { }

	public KnockoutPhaseDescription get_KnockoutPhase() { }

	public Vector3 get_Mark() { }

	public Vector3 get_PingMark() { }

	public long get_PingMarkTs() { }

	public PingMarkTypeDescription get_PingMarkType() { }

	public PartyReadyCheckStatusDescription get_ReadyCheckBecomeRobberStatusDescription() { }

	public long get_ReviveEndTs() { }

	public PlayerRoleDescription get_Role() { }

}

