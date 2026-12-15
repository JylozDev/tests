namespace Game.Battle.LocationEffects;

public class LocationHitDisposable : IDisposableContent<ParticleSystem>, IDisposable
{
	private readonly IDisposableContent<LocationHitParticleView> _content; //Field offset: 0x10

	public override ParticleSystem Value
	{
		 get { } //Length: 80
	}

	public LocationHitDisposable(IDisposableContent<LocationHitParticleView> content) { }

	public override void Dispose() { }

	public override ParticleSystem get_Value() { }

}

