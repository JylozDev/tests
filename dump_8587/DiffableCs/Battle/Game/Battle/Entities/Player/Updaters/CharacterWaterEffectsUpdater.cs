namespace Game.Battle.Entities.Player.Updaters;

public class CharacterWaterEffectsUpdater : IUpdater
{
	private readonly CharacterWaterZonesModel _characterWaterZonesModel; //Field offset: 0x10
	private readonly ParticleSystem _particleSystem; //Field offset: 0x18
	private readonly float _defaultEmissionRate; //Field offset: 0x20
	private EmissionModule _emissionModule; //Field offset: 0x28
	private bool _previousIsCharacterInWater; //Field offset: 0x30

	public CharacterWaterEffectsUpdater(CharacterWaterZonesModel characterWaterZonesModel, ParticleSystem waterEffectsParticleSystem) { }

	public override void Update() { }

	private void UpdateEmission(bool isCharacterInWater) { }

}

