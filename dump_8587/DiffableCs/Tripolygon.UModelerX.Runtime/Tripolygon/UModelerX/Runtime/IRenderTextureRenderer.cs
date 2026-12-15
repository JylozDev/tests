namespace Tripolygon.UModelerX.Runtime;

public interface IRenderTextureRenderer
{

	public bool EnableCustomRenderer
	{
		 get { } //Length: 0
	}

	public bool get_EnableCustomRenderer() { }

	public void Render(string shaderTag) { }

	public bool SetCamera(GameObject renderCameraGameObject, GameObject cameraSourceGameObject) { }

}

