namespace Game.Battle.BreakableCollider;

public class BreakableColliderItemViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<BreakableColliderDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private List<BreakableColliderHitTypeViewDescription> _list; //Field offset: 0x18
	private readonly Dictionary<String, BreakableColliderHitTypeViewDescription> _dictionary; //Field offset: 0x20

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<BreakableColliderDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BreakableColliderItemViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<BreakableColliderDescription> get_Identified() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<BreakableColliderDescription> value) { }

	public bool TryGetValue(BreakableColliderHitTypeDescription description, out BreakableColliderHitTypeViewDescription viewDescription) { }

}

