namespace Game.Battle.EntityModel.Helicopter.Stats.View;

public class HelicopterStatsDebugView : MonoBehaviour
{
	[SerializeField]
	private GameObject _gameObject; //Field offset: 0x20
	[DebugGUIPrint]
	public float ForwardVelocityInMS; //Field offset: 0x28
	[DebugGUIPrint]
	public float ForwardVelocityInKH; //Field offset: 0x2C
	[DebugGUIPrint]
	public float SideVelocityInMS; //Field offset: 0x30
	[DebugGUIPrint]
	public float SideVelocityInKH; //Field offset: 0x34
	[DebugGUIPrint]
	public float Height; //Field offset: 0x38
	private HelicopterEntityModel _helicopterEntityModel; //Field offset: 0x40
	private bool _isEnabled; //Field offset: 0x48

	public HelicopterStatsDebugView() { }

	public void SetEnabled(bool value) { }

	public void SetHelicopter(HelicopterEntityModel helicopterEntityModel) { }

	private void Start() { }

}

