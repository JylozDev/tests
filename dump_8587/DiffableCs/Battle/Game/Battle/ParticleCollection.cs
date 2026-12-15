namespace Game.Battle;

public class ParticleCollection : IDisposable
{
	private readonly Dictionary<WeaponDescription, IDisposableContent`1<ParticleSystem>> _shotSmoke; //Field offset: 0x10

	public ParticleCollection() { }

	public void AddParticles(WeaponDescription weaponDescription, WeaponViewDescription weaponViewDescription) { }

	public override void Dispose() { }

	public ParticleSystem GetShotSmoke(WeaponDescription weaponDescription) { }

}

