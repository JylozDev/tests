namespace Tripolygon.UModeler.Models;

public interface IPropertySerializer
{

	public bool CanWrite
	{
		 get { } //Length: 0
	}

	public void DeleteValue(string key) { }

	public bool get_CanWrite() { }

	public object GetValue(string key, Type propertyType) { }

	public void SetValue(string key, Type propertyType, object value) { }

}

