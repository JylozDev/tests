namespace Game.Battle.UiUpdater.EntityMarkerModel;

public class CopVehicleEntityMarkerModel : EntityMarkerModel
{
	private readonly Func<PlayerRoleDescription, Boolean> _whoCanSee; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly CharacterRoleViewDescriptions _viewDescriptions; //Field offset: 0x28
	private readonly VehicleOwnersModel _vehicleOwnersModel; //Field offset: 0x30
	private readonly PartyModel _partyModel; //Field offset: 0x38
	private readonly MapTransformModel _mapTransformModel; //Field offset: 0x40
	private bool _hasRadioUpgradeInPlayerCar; //Field offset: 0x48
	[CompilerGenerated]
	private readonly List<PartyMemberSlotDescription> <InVehiclePartySlots>k__BackingField; //Field offset: 0x50

	public List<PartyMemberSlotDescription> InVehiclePartySlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public virtual bool IsVisible
	{
		 get { } //Length: 809
	}

	public virtual IPositionModel Position
	{
		 get { } //Length: 5
	}

	public virtual IRotationModel Rotation
	{
		 get { } //Length: 5
	}

	public UserColorType UserColorType
	{
		 get { } //Length: 138
	}

	public CopVehicleEntityMarkerModel(MapVehicleData data, Func<PlayerRoleDescription, Boolean> whoCanSee, IBattleEntitiesModel battleEntitiesModel, PartyModel partyModel, CharacterRoleViewDescriptions viewDescriptions, VehicleOwnersModel vehicleOwnersModel) { }

	[CompilerGenerated]
	public List<PartyMemberSlotDescription> get_InVehiclePartySlots() { }

	public virtual bool get_IsVisible() { }

	public virtual IPositionModel get_Position() { }

	public virtual IRotationModel get_Rotation() { }

	public UserColorType get_UserColorType() { }

	private bool HasItemAccess(PlayerEntityModel player) { }

	private bool IsMatchDistance(PlayerEntityModel player) { }

	private bool IsPartyCar(int entityId) { }

	private bool IsPlayerInside(PlayerEntityModel player) { }

	private void RecalculatePartyMembersInside(out bool hasPartyMembersInside) { }

	public void SetRadioUpgradeInPlayerCar(bool isInCar) { }

	public virtual void UpdateTransform() { }

}

