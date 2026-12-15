namespace Game.Battle.UiUpdater.EntityMarkerModel;

public abstract class EntityMarkerModel : IEntityMarkerModel
{
	private readonly IPrimitiveData<Int32> _entityIdData; //Field offset: 0x10

	protected int EntityId
	{
		 get { } //Length: 70
	}

	protected bool IsEmpty
	{
		 get { } //Length: 77
	}

	public abstract bool IsVisible
	{
		 get { } //Length: 0
	}

	public abstract IPositionModel Position
	{
		 get { } //Length: 0
	}

	public abstract IRotationModel Rotation
	{
		 get { } //Length: 0
	}

	protected EntityMarkerModel(IPrimitiveData<Int32> entityIdData) { }

	protected int get_EntityId() { }

	protected bool get_IsEmpty() { }

	public abstract bool get_IsVisible() { }

	public abstract IPositionModel get_Position() { }

	public abstract IRotationModel get_Rotation() { }

	public abstract void UpdateTransform() { }

}

