namespace Game.Battle.BreakableCollider;

public class BreakableEffectItemViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<BreakableEffectViewDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private List<BreakableColliderHitTypeViewDescription> _list; //Field offset: 0x18
	private readonly Dictionary<String, BreakableColliderHitTypeViewDescription> _dictionary; //Field offset: 0x20

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<BreakableEffectViewDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BreakableEffectItemViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<BreakableEffectViewDescription> get_Identified() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<BreakableEffectViewDescription> value) { }

	public bool TryGetValue(BreakableColliderHitTypeDescription description, out BreakableColliderHitTypeViewDescription viewDescription) { }

}

