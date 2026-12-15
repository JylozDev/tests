namespace UnityEngine;

[Flags]
public enum CameraType : int
{
	Game = 1,
	SceneView = 2,
	Preview = 4,
	VR = 8,
	Reflection = 16,
}

