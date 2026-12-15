namespace Game.Battle.Entities.Plot.CashLoot;

[RequireComponent(typeof(Collider))]
public class CashZone : MonoBehaviour
{
	[SerializeField]
	private float _cooldownInSeconds; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SoundEmitter>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <HasCash>k__BackingField; //Field offset: 0x30
	private int _spatialStructId; //Field offset: 0x34
	private float _emitCooldownEndTs; //Field offset: 0x38

	public bool HasCash
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool InCooldown
	{
		 get { } //Length: 37
	}

	public private GameObject SoundEmitter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CashZone() { }

	private void Awake() { }

	[CompilerGenerated]
	public bool get_HasCash() { }

	public bool get_InCooldown() { }

	[CompilerGenerated]
	public GameObject get_SoundEmitter() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void set_HasCash(bool value) { }

	[CompilerGenerated]
	private void set_SoundEmitter(GameObject value) { }

	public void SetCooldown() { }

}

