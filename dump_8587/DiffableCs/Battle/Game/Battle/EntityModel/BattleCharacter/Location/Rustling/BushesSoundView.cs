namespace Game.Battle.EntityModel.BattleCharacter.Location.Rustling;

[RequireComponent(typeof(Collider))]
public class BushesSoundView : MonoBehaviour
{
	[SerializeField]
	private GameObject _soundEmitter; //Field offset: 0x20
	[SerializeField]
	private Event _startEvent; //Field offset: 0x28
	[SerializeField]
	private Event _endEvent; //Field offset: 0x30
	private int _spatialStructId; //Field offset: 0x38
	private int _rustleObjectEntranceCount; //Field offset: 0x3C

	public BushesSoundView() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnTriggerEnterCallback(int _, Collider other) { }

	private void OnTriggerExitCallback(int _, Collider other) { }

	private void Update() { }

}

