namespace Utils.Grass.Scripts.Editor;

[CreateAssetMenu(fileName = "PrototypesSettingsViewDescriptions", menuName = "ScriptableObjects/Prototypes/PrototypesSettingsViewDescriptions")]
[DefaultMember("Item")]
public class PrototypesSettingsViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private float2 <DefaultVisibleDistance>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private float <DefaultLodSwitchOffsetDistance>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Shader <DepthPrePassShader>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private List<PrototypeSettingsViewDescription> _list; //Field offset: 0x30
	private readonly Dictionary<PrototypeViewDescription, PrototypeSettingsViewDescription> _dictionary; //Field offset: 0x38
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<PrototypeViewDescription, PrototypeSettingsViewDescription> <Dictionary>k__BackingField; //Field offset: 0x40

	public private float DefaultLodSwitchOffsetDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float2 DefaultVisibleDistance
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public Shader DepthPrePassShader
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private ReadOnlyDictionaryNonAlloc<PrototypeViewDescription, PrototypeSettingsViewDescription> Dictionary
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PrototypeSettingsViewDescription Item
	{
		 get { } //Length: 83
	}

	public PrototypesSettingsViewDescriptions() { }

	[CompilerGenerated]
	public float get_DefaultLodSwitchOffsetDistance() { }

	[CompilerGenerated]
	public float2 get_DefaultVisibleDistance() { }

	[CompilerGenerated]
	public Shader get_DepthPrePassShader() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<PrototypeViewDescription, PrototypeSettingsViewDescription> get_Dictionary() { }

	public PrototypeSettingsViewDescription get_Item(PrototypeViewDescription prototype) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_DefaultLodSwitchOffsetDistance(float value) { }

	[CompilerGenerated]
	private void set_DefaultVisibleDistance(float2 value) { }

	[CompilerGenerated]
	public void set_DepthPrePassShader(Shader value) { }

	[CompilerGenerated]
	private void set_Dictionary(ReadOnlyDictionaryNonAlloc<PrototypeViewDescription, PrototypeSettingsViewDescription> value) { }

}

