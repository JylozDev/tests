namespace Tripolygon.UModeler.Models.Descriptors;

public class UMPropertyDescriptorFloatArray : UMPropertyDescriptor
{
	[UMPropertyTypeConverter(typeof(SerializableFloatArray))]
	private class FloatArrayConverter : TypeConverter
	{

		public FloatArrayConverter() { }

		public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

		public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

		public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	}

	[CompilerGenerated]
	private readonly TypeConverter <Converter>k__BackingField; //Field offset: 0xF8

	public virtual TypeConverter Converter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual object DefaultValue
	{
		 get { } //Length: 68
	}

	public virtual Type SerializationType
	{
		 get { } //Length: 50
	}

	public UMPropertyDescriptorFloatArray(PropertyInfo propertyInfo) { }

	[CompilerGenerated]
	public virtual TypeConverter get_Converter() { }

	public virtual object get_DefaultValue() { }

	public virtual Type get_SerializationType() { }

}

