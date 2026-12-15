namespace Game.Battle.Entities.Plot.CashLoot;

[RequireComponent(typeof(Collider))]
public class CashZoneSoundView : MonoBehaviour
{
	[SerializeField]
	private Event _exitEvent; //Field offset: 0x20
	private int _spatialStructId; //Field offset: 0x28

	public CashZoneSoundView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnTriggerExitCallback(int _, Collider other) { }

	private void Update() { }

}

