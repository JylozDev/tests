namespace Game.Battle.Entities.FurnitureLoot;

public class FurnitureLootPositionViewUpdater : IUpdater
{
	private readonly IPositionModel _positionModel; //Field offset: 0x10
	private readonly FurnitureLootView _view; //Field offset: 0x18
	private Vector3 _position; //Field offset: 0x20

	public FurnitureLootPositionViewUpdater(IPositionModel positionModel, FurnitureLootView view) { }

	public override void Update() { }

}

