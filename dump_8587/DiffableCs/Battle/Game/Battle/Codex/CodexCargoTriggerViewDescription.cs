namespace Game.Battle.Codex;

public class CodexCargoTriggerViewDescription : ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CodexDescription> <Codex>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private List<IdentifiedProperty`1<CargoDescription>> <Cargos>k__BackingField; //Field offset: 0x20

	public private List<IdentifiedProperty`1<CargoDescription>> Cargos
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IdentifiedProperty<CodexDescription> Codex
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CodexCargoTriggerViewDescription() { }

	[CompilerGenerated]
	public List<IdentifiedProperty`1<CargoDescription>> get_Cargos() { }

	[CompilerGenerated]
	public IdentifiedProperty<CodexDescription> get_Codex() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Cargos(List<IdentifiedProperty`1<CargoDescription>> value) { }

	[CompilerGenerated]
	private void set_Codex(IdentifiedProperty<CodexDescription> value) { }

}

