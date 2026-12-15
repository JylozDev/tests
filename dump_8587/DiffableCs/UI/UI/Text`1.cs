namespace UI;

public class Text : ISerializationCallbackReceiver, IText
{
	internal struct ReadOnly
	{
		[SerializeField]
		internal LocalizedString _localizedString; //Field offset: 0x0

		public Text<T1> Clone() { }

		public static Text<T1> op_Implicit(ReadOnly<T1> readOnlyText) { }

	}

	internal static Configuration[] _configuration; //Field offset: 0x0
	internal readonly List<Object> _arguments; //Field offset: 0x0
	internal ILocalizationArgument<T1> _arg1; //Field offset: 0x0
	[SerializeField]
	internal LocalizedString _localizedString; //Field offset: 0x0

	public T1 Arg1
	{
		 set { } //Length: 118
	}

	public override LocalizedString StringReference
	{
		 get { } //Length: 5
	}

	private static Text`1() { }

	private Text`1() { }

	public Text`1(LocalizedString localizedString) { }

	public override LocalizedString get_StringReference() { }

	public override string GetLocalizedString() { }

	public Text<T1> Set(T1 arg1) { }

	public void set_Arg1(T1 value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

