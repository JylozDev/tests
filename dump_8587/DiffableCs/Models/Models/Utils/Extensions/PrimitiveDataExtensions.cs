namespace Models.Utils.Extensions;

[Extension]
public static class PrimitiveDataExtensions
{

	[Extension]
	public static void TrySetValue(IPrimitiveData<String> data, string value) { }

	[Extension]
	public static void TrySetValue(IPrimitiveData<T> data, T value) { }

	[Extension]
	public static void TrySetValue(IPrimitiveData<T> data, IIdentified value) { }

	[Extension]
	public static void TrySetValue(IPrimitiveData<Single> data, float value, float eps) { }

	[Extension]
	public static void TrySetValue(ValueTuple<IPrimitiveData`1<Single>, IPrimitiveData`1<Single>, IPrimitiveData`1<Single>> data, in Vector3 value, float eps) { }

	[Extension]
	public static void TrySetValue(ValueTuple<IPrimitiveData`1<Single>, IPrimitiveData`1<Single>, IPrimitiveData`1<Single>, IPrimitiveData`1<Single>> data, in Quaternion value, float eps) { }

	[Extension]
	public static void TrySetValue(IPrimitiveData<Vector2> data, in Vector2 value, float eps) { }

	[Extension]
	public static void TrySetValue(IPrimitiveData<Vector3> data, in Vector3 value, float eps) { }

	[Extension]
	public static void TrySetValue(IPrimitiveData<Vector4> data, in Vector4 value, float eps) { }

	[Extension]
	public static void TrySetValue(IPrimitiveData<Vector4> data, in Quaternion value, float eps) { }

}

