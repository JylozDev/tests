namespace Game.Battle.Entities.Helicopter.Updaters;

public class HelicopterBladeBlurUpdater : IUpdater
{
	private readonly HelicopterEngineClientModel _helicopterEngineClientModel; //Field offset: 0x10
	private readonly HelicopterBladeBlurView _helicopterBladeBlurView; //Field offset: 0x18
	private float _normalizedSpeed; //Field offset: 0x20
	private bool _isBladeRenderersActive; //Field offset: 0x24
	private bool _isBlurRenderersActive; //Field offset: 0x25

	public HelicopterBladeBlurUpdater(HelicopterEngineClientModel helicopterEngineClientModel, HelicopterBladeBlurView helicopterBladeBlurView) { }

	public override void Update() { }

}

