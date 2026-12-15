namespace UnityEngine.Localization.SmartFormat.Extensions;

public class TemplateFormatter : FormatterBase
{
	private class Template
	{
		public string name; //Field offset: 0x10
		public string text; //Field offset: 0x18
		[CompilerGenerated]
		private Format <Format>k__BackingField; //Field offset: 0x20

		public Format Format
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Template() { }

		[CompilerGenerated]
		public Format get_Format() { }

		[CompilerGenerated]
		public void set_Format(Format value) { }

	}

	[SerializeField]
	private List<Template> m_Templates; //Field offset: 0x18
	private IDictionary<String, Format> m_TemplatesDict; //Field offset: 0x20
	private SmartFormatter m_Formatter; //Field offset: 0x28

	public virtual String[] DefaultNames
	{
		 get { } //Length: 155
	}

	public SmartFormatter Formatter
	{
		 get { } //Length: 42
		 set { } //Length: 13
	}

	private IDictionary<String, Format> Templates
	{
		private get { } //Length: 1147
	}

	public TemplateFormatter() { }

	public void Clear() { }

	public virtual String[] get_DefaultNames() { }

	public SmartFormatter get_Formatter() { }

	private IDictionary<String, Format> get_Templates() { }

	public virtual void OnAfterDeserialize() { }

	public void Register(string templateName, string template) { }

	public bool Remove(string templateName) { }

	public void set_Formatter(SmartFormatter value) { }

	public virtual bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

}

