namespace Tripolygon.UModelerX.Runtime;

public struct PathData
{
	[SerializeField]
	public String[] pathNames; //Field offset: 0x0

	public string TransformName
	{
		 get { } //Length: 72
	}

	public PathData Clone() { }

	public virtual bool Equals(object obj) { }

	public static Transform FindRelativeTransform(Transform fromTransform, PathData toPathData) { }

	public static Transform FindRelativeTransform(Transform fromTransform, PathData toPathData, out Transform lastSearchedTransform, out int searchFailedIndexOf) { }

	public string get_TransformName() { }

	public static List<Transform> GetFullParentObject(Transform transform) { }

	public virtual int GetHashCode() { }

	public static PathData GetRelativePath(Transform fromTransform, Transform toTransform) { }

	public static int GetSharedParentPath(Transform transformA, Transform transformB, bool SameDepth) { }

	public void GoParent() { }

	public bool IsChild() { }

	public bool IsEmpty() { }

	public static bool op_Equality(PathData lhs, PathData rhs) { }

	public static bool op_Inequality(PathData lhs, PathData rhs) { }

	public PathData Reset() { }

	public virtual string ToString() { }

}

