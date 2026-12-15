namespace UnityEngine;

public struct LazyLoadReference
{
	[SerializeField]
	private int m_InstanceID; //Field offset: 0x0

	public T asset
	{
		 get { } //Length: 231
		 set { } //Length: 249
	}

	public bool isSet
	{
		 get { } //Length: 41
	}

	public T get_asset() { }

	public bool get_isSet() { }

	public static LazyLoadReference<T> op_Implicit(T asset) { }

	public void set_asset(T value) { }

}

