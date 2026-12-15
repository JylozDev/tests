namespace Game.Battle.LocationEffects;

public class LocationHitParticleView : MonoBehaviour
{
	[SerializeField]
	public ParticleSystem Hit; //Field offset: 0x20
	[SerializeField]
	private GameObject _decal; //Field offset: 0x28

	public LocationHitParticleView() { }

	public void ShowDecal(bool enable) { }

}

