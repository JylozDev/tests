namespace UnityEngine.Audio;

[UsedByNativeCode]
public interface IAudioGenerator : ICapabilities
{

	public GeneratorInstance CreateInstance(ControlContext context, Nullable<AudioFormat> nestedFormat, CreationParameters creationParameters) { }

}

