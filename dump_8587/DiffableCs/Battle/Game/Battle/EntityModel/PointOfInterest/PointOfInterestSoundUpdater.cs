namespace Game.Battle.EntityModel.PointOfInterest;

public class PointOfInterestSoundUpdater : IStoppedUpdater
{
	private readonly SoundEmitter _soundEmitter; //Field offset: 0x10
	private readonly Transform _soundEntityTransform; //Field offset: 0x18
	private readonly PointOfInterestModel _serverModel; //Field offset: 0x20
	private readonly Event _damageHit; //Field offset: 0x28
	private readonly Event _giveItem; //Field offset: 0x30
	private bool _lastDamageSoundToggle; //Field offset: 0x38
	private bool _lastItemSoundToggle; //Field offset: 0x39

	public PointOfInterestSoundUpdater(PointOfInterestViewDescriptions viewDescriptions, SoundEmitter soundEmitter, Transform soundEntityTransform, PointOfInterestModel serverModel) { }

	public override void Stop() { }

	public override void Update() { }

}

