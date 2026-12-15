namespace System.Text.Json.Serialization;

internal abstract class JsonObjectConverter : JsonResumableConverter<T>
{

	internal virtual bool CanPopulate
	{
		internal get { } //Length: 3
	}

	protected JsonObjectConverter`1() { }

	internal virtual bool get_CanPopulate() { }

	virtual ConverterStrategy GetDefaultConverterStrategy() { }

}

