namespace Game.Battle.UiUpdater.EntityMarkerModel;

public class CharacterEntityMarkerModel : EntityMarkerModel
{
	private readonly MapVisibleEntityData _data; //Field offset: 0x18
	private readonly Func<PlayerRoleDescription, Boolean> _whoCanSee; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly PartyModel _partyModel; //Field offset: 0x30
	private readonly LerpPositionModel _positionModel; //Field offset: 0x38

	public virtual bool IsVisible
	{
		 get { } //Length: 400
	}

	public virtual IPositionModel Position
	{
		 get { } //Length: 5
	}

	public virtual IRotationModel Rotation
	{
		 get { } //Length: 3
	}

	public CharacterEntityMarkerModel(MapVisibleEntityData data, Func<PlayerRoleDescription, Boolean> whoCanSee, IBattleEntitiesModel battleEntitiesModel, PartyModel partyModel) { }

	public virtual bool get_IsVisible() { }

	public virtual IPositionModel get_Position() { }

	public virtual IRotationModel get_Rotation() { }

	public virtual void UpdateTransform() { }

}

