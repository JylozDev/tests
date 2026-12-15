namespace Game.Battle.TargetHint;

[CreateAssetMenu(fileName = "TargetHintViewDescriptions", menuName = "ScriptableObjects/ViewDescription/TargetHintViewDescriptions")]
public class TargetHintViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	public TargetHintViewDescription KeyboardDescription; //Field offset: 0x18
	[SerializeField]
	public TargetHintViewDescription TouchDescription; //Field offset: 0x20
	[SerializeField]
	public float MinDistance; //Field offset: 0x28
	[SerializeField]
	public float MaxDistance; //Field offset: 0x2C
	[SerializeField]
	public float MinVehicleDistance; //Field offset: 0x30
	[SerializeField]
	public float MaxVehicleDistance; //Field offset: 0x34
	[CompilerGenerated]
	private float <MaxDistanceSqr>k__BackingField; //Field offset: 0x38

	public private float MaxDistanceSqr
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public TargetHintViewDescriptions() { }

	[CompilerGenerated]
	public float get_MaxDistanceSqr() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_MaxDistanceSqr(float value) { }

}

