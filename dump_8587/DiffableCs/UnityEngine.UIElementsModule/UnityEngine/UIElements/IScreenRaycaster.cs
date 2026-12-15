namespace UnityEngine.UIElements;

internal interface IScreenRaycaster
{

	public IEnumerable<ValueTuple`3<Ray, Camera, Boolean>> MakeRay(Vector2 mousePosition, int pointerId, Nullable<Int32> targetDisplay) { }

	public void Update() { }

}

