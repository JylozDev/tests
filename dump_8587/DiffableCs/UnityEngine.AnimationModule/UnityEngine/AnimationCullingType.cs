namespace UnityEngine;

public enum AnimationCullingType : int
{
	AlwaysAnimate = 0,
	BasedOnRenderers = 1,
	BasedOnClipBounds = 2,
	BasedOnUserBounds = 3,
}

