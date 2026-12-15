namespace UI;

public class Text : ISerializationCallbackReceiver, IText
{
	internal struct ReadOnly
	{
		[SerializeField]
		internal LocalizedString _localizedString; //Field offset: 0x0

		public Text<T1, T2> Clone() { }

		public static Text<T1, T2> op_Implicit(ReadOnly<T1, T2> readOnlyText) { }

	}

	internal static Configuration[] _configuration; //Field offset: 0x0
	internal readonly List<Object> _arguments; //Field offset: 0x0
	internal ILocalizationArgument<T1> _arg1; //Field offset: 0x0
	internal ILocalizationArgument<T2> _arg2; //Field offset: 0x0
	[SerializeField]
	internal LocalizedString _localizedString; //Field offset: 0x0

	public T1 Arg1
	{
		 set { } //Length: 118
	}

	public T2 Arg2
	{
		 set { } //Length: 230
	}

	public override LocalizedString StringReference
	{
		 get { } //Length: 5
	}

	private static Text`2() { }

	private Text`2() { }

	public Text`2(LocalizedString localizedString) { }

	public override LocalizedString get_StringReference() { }

	public override string GetLocalizedString() { }

	public Text<T1, T2> Set(T1 arg1, T2 arg2) { }

	public void set_Arg1(T1 value) { }

	public void set_Arg2(T2 value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

