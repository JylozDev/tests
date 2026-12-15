namespace Tripolygon.UModeler.Models;

internal class InternalChildPropertyDescriptor : PropertyDescriptor
{
	private readonly PropertyInfo propertyInfo; //Field offset: 0x88

	public virtual Type ComponentType
	{
		 get { } //Length: 45
	}

	public virtual string Description
	{
		 get { } //Length: 211
	}

	public virtual string DisplayName
	{
		 get { } //Length: 221
	}

	public virtual bool IsBrowsable
	{
		 get { } //Length: 186
	}

	public virtual bool IsReadOnly
	{
		 get { } //Length: 50
	}

	public virtual Type PropertyType
	{
		 get { } //Length: 45
	}

	public InternalChildPropertyDescriptor(PropertyInfo propertyInfo) { }

	public virtual bool CanResetValue(object component) { }

	public virtual Type get_ComponentType() { }

	public virtual string get_Description() { }

	public virtual string get_DisplayName() { }

	public virtual bool get_IsBrowsable() { }

	public virtual bool get_IsReadOnly() { }

	public virtual Type get_PropertyType() { }

	public virtual object GetValue(object component) { }

	public virtual void ResetValue(object component) { }

	public virtual void SetValue(object component, object value) { }

	public virtual bool ShouldSerializeValue(object component) { }

}

