namespace Game.Battle.GrenadeExplosion;

public class GrenadeCameraShakingModelUpdater : IUpdater
{
	private readonly GrenadesExplosionsModel _grenadesExplosionsModel; //Field offset: 0x10
	private readonly ITransformModel _transformModel; //Field offset: 0x18
	private readonly GrenadeCameraShakingModel _grenadeCameraShakingModel; //Field offset: 0x20
	private readonly GrenadeViewDescriptions _grenadeViewDescriptions; //Field offset: 0x28
	private readonly AimingModel _aimingModel; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38

	public GrenadeCameraShakingModelUpdater(GrenadesExplosionsModel grenadesExplosionsModel, ITransformModel transformModel, GrenadeCameraShakingModel grenadeCameraShakingModel, GrenadeViewDescriptions grenadeViewDescriptions, AimingModel aimingModel, INow now, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	public override void Update() { }

}

