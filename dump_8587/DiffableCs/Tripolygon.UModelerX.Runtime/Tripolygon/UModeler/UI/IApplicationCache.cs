namespace Tripolygon.UModeler.UI;

public interface IApplicationCache
{

	public bool Contains(string key) { }

	public object GetValue(string key) { }

	public object GetValue(string key, object defaultValue) { }

	public bool Remove(string key) { }

	public void SetValue(string key, object value, DateTime expiredTime) { }

}

