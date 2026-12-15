namespace UI;

public class TextLabel : ISerializationCallbackReceiver
{
	internal static Configuration _configuration1; //Field offset: 0x0
	internal static Configuration _configuration2; //Field offset: 0x0
	internal static Configuration _configuration3; //Field offset: 0x0
	internal readonly List<Object> _arguments; //Field offset: 0x0
	internal ILocalizationArgument<T1> _arg1; //Field offset: 0x0
	internal ILocalizationArgument<T2> _arg2; //Field offset: 0x0
	internal ILocalizationArgument<T3> _arg3; //Field offset: 0x0
	[SerializeField]
	internal LocalizeStringEvent _string; //Field offset: 0x0

	public LocalizeStringEvent String
	{
		 get { } //Length: 5
	}

	private static TextLabel`3() { }

	private TextLabel`3() { }

	public LocalizeStringEvent get_String() { }

	public void Reassign() { }

	public void Set(T1 arg1, T2 arg2, T3 arg3) { }

	public void SetActive(bool state) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	public void Update() { }

}

