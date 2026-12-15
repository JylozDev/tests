namespace Tripolygon.UModelerX.Runtime;

[Flags]
public enum UModelerXFlags : int
{
	None = 0,
	IsPrefabAsset = 1,
	IsPrefabInstance = 2,
	IsRegularPrefab = 4,
	IsAnyPrefab = 8,
}

