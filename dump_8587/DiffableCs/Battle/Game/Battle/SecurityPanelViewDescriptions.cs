namespace Game.Battle;

[CreateAssetMenu(fileName = "SecurityPanelViewDescriptions", menuName = "ScriptableObjects/ViewDescription/SecurityPanelViewDescriptions")]
[DefaultMember("Item")]
public class SecurityPanelViewDescriptions : ScriptableObject, ISerializationCallbackReceiver, IEnumerable<SecurityPanelViewDescription>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SecurityPanelViewDescription, Boolean> <>9__7_0; //Field offset: 0x8
		public static Func<SecurityPanelViewDescription, String> <>9__7_1; //Field offset: 0x10
		public static Func<SecurityPanelViewDescription, Boolean> <>9__7_2; //Field offset: 0x18
		public static Func<SecurityPanelViewDescription, String> <>9__7_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>b__7_0(SecurityPanelViewDescription v) { }

		internal string <UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>b__7_1(SecurityPanelViewDescription v) { }

		internal bool <UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>b__7_2(SecurityPanelViewDescription v) { }

		internal string <UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>b__7_3(SecurityPanelViewDescription v) { }

	}

	[SerializeField]
	private List<SecurityPanelViewDescription> _list; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Event <Haked>k__BackingField; //Field offset: 0x20
	private readonly Dictionary<String, SecurityPanelViewDescription> _dictionary; //Field offset: 0x28
	[CompilerGenerated]
	private String[] <AlarmsPanels>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private String[] <CamerasPanels>k__BackingField; //Field offset: 0x38

	public private String[] AlarmsPanels
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private String[] CamerasPanels
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event Haked
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SecurityPanelViewDescription Item
	{
		 get { } //Length: 89
	}

	public SecurityPanelViewDescription Item
	{
		 get { } //Length: 83
	}

	public SecurityPanelViewDescriptions() { }

	[CompilerGenerated]
	public String[] get_AlarmsPanels() { }

	[CompilerGenerated]
	public String[] get_CamerasPanels() { }

	[CompilerGenerated]
	public Event get_Haked() { }

	public SecurityPanelViewDescription get_Item(SecurityPanelDescription description) { }

	public SecurityPanelViewDescription get_Item(string id) { }

	public override IEnumerator<SecurityPanelViewDescription> GetEnumerator() { }

	[CompilerGenerated]
	private void set_AlarmsPanels(String[] value) { }

	[CompilerGenerated]
	private void set_CamerasPanels(String[] value) { }

	[CompilerGenerated]
	private void set_Haked(Event value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

