namespace Game.Global;

public class RegionNamesViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	private class RegionName
	{
		[SerializeField]
		public string _id; //Field offset: 0x10
		[SerializeField]
		public LocalizedString _name; //Field offset: 0x18

		public RegionName() { }

	}

	[SerializeField]
	private List<RegionName> _regionNames; //Field offset: 0x18
	[SerializeField]
	private LocalizedString _fallback; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<LocalizedString, String, String> <DropdownRegionTextTemplate>k__BackingField; //Field offset: 0x28
	private readonly Dictionary<String, LocalizedString> _dictionary; //Field offset: 0x30

	public private ReadOnly<LocalizedString, String, String> DropdownRegionTextTemplate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public RegionNamesViewDescription() { }

	[CompilerGenerated]
	public ReadOnly<LocalizedString, String, String> get_DropdownRegionTextTemplate() { }

	public LocalizedString GetName(string regionId) { }

	[CompilerGenerated]
	private void set_DropdownRegionTextTemplate(ReadOnly<LocalizedString, String, String> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

