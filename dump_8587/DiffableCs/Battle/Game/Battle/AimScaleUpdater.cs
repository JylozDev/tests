namespace Game.Battle;

public class AimScaleUpdater : IUpdater
{
	private readonly CanvasScaler _viewCanvasNoScale; //Field offset: 0x10
	private readonly Canvas _viewUICanvas; //Field offset: 0x18
	private int _oldScale; //Field offset: 0x20

	public AimScaleUpdater(CanvasScaler viewCanvasNoScale, Canvas viewUICanvas) { }

	public override void Update() { }

}

