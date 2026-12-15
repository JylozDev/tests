namespace UnityEngine.Localization;

[UxmlObject]
internal class LocalVariable
{
	[CompilerGenerated]
	internal class UxmlSerializedData : UxmlSerializedData
	{
		[SerializeReference]
		[UxmlObjectReference]
		private UxmlSerializedData Variable; //Field offset: 0x18
		[Delayed]
		[SerializeField]
		private string Name; //Field offset: 0x20
		[HideInInspector]
		[SerializeField]
		[UxmlIgnore]
		private UxmlAttributeFlags Variable_UxmlAttributeFlags; //Field offset: 0x28
		[HideInInspector]
		[SerializeField]
		[UxmlIgnore]
		private UxmlAttributeFlags Name_UxmlAttributeFlags; //Field offset: 0x29

		public UxmlSerializedData() { }

		public virtual object CreateInstance() { }

		public virtual void Deserialize(object obj) { }

		[Conditional("UNITY_EDITOR")]
		[RegisterUxmlCache]
		public static void Register() { }

	}

	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IVariable <Variable>k__BackingField; //Field offset: 0x18

	[Delayed]
	[UxmlAttribute]
	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[UxmlObjectReference]
	public IVariable Variable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LocalVariable() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public IVariable get_Variable() { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Variable(IVariable value) { }

}

