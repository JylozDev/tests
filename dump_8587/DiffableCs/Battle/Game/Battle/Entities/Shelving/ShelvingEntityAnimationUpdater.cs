namespace Game.Battle.Entities.Shelving;

public class ShelvingEntityAnimationUpdater : IUpdater
{
	private readonly ShelvingEntityView _shelvingView; //Field offset: 0x10
	private readonly ShelvingModel _shelvingModel; //Field offset: 0x18

	public ShelvingEntityAnimationUpdater(ShelvingEntityView shelvingView, ShelvingModel shelvingModel) { }

	private bool IsShelvingOpened() { }

	public override void Update() { }

}

