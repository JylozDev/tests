namespace Game.Battle.EntityModel.BattleCharacter.Location.Rustling;

[RequireComponent(typeof(Collider))]
public class RustlingSoundView : MonoBehaviour, IComponentContent
{
	[SerializeField]
	private AkGameObj _gameObj; //Field offset: 0x20
	[SerializeField]
	private Event _rustling; //Field offset: 0x28
	[SerializeField]
	private Event _rustlingStop; //Field offset: 0x30
	private int _spatialStructId; //Field offset: 0x38
	private int _rustleObjectEntranceCount; //Field offset: 0x3C

	public RustlingSoundView() { }

	private void Awake() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	private void OnDestroy() { }

	private void OnTriggerEnterCallback(int _, Collider other) { }

	private void OnTriggerExitCallback(int _, Collider other) { }

	private void Update() { }

}

