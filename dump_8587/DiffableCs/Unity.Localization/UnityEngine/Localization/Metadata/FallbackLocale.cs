namespace UnityEngine.Localization.Metadata;

[Metadata(AllowedTypes = MetadataType::Locale (1))]
public class FallbackLocale : IMetadata
{
	[SerializeField]
	private Locale m_Locale; //Field offset: 0x10

	public Locale Locale
	{
		 get { } //Length: 5
		 set { } //Length: 414
	}

	public FallbackLocale() { }

	public FallbackLocale(Locale fallback) { }

	public Locale get_Locale() { }

	internal bool IsCyclic(Locale locale) { }

	public void set_Locale(Locale value) { }

}

