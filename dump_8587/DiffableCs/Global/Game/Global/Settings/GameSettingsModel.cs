namespace Game.Global.Settings;

public class GameSettingsModel : CompositeChangeBuffer
{
	[CompilerGenerated]
	private IChangeBufferValue<String> <Localization>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IChangeBufferValue<SoundLocalizationDescription> <SoundLocalization>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <KeyMarker3dInHud>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private IChangeBufferValue<Single> <Sensitivity>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private IChangeBufferValue<Single> <SensitivityAim>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <CrouchHolding>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <InvertMouseY>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <SprintHolding>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <AimHolding>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <UseAutoRepeat>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <CloseInfoDialogOnCameraMove>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private IChangeBufferValue<HelicopterInputSetting> <HelicopterInput>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private IChangeBufferValue<String> <SoundOutputDevice>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private IChangeBufferValue<Single> <MasterVolume>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private IChangeBufferValue<Single> <GameMusicVolume>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private IChangeBufferValue<Single> <RadioVolume>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private IChangeBufferValue<Single> <VoicesVolume>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private IChangeBufferValue<Single> <EffectsVolume>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <KeepAudioPlayingOnFocusLoss>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <SoundIndications>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private IChangeBufferValue<Single> <RenderScale>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private IChangeBufferValue<ShadowQualityPresetDescription> <ShadowsQualityPreset>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <AdditionalLights>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <AdditionalShadows>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <Postprocessing>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <VSync>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private IChangeBufferValue<FrameRateSetting> <FrameRate>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <DepthOfField>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private IChangeBufferValue<Single> <LODBias>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <LODCrossFade>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <HDR>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <HBAO>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private IChangeBufferValue<GrassQualityPresetDescription> <GrassQualityPreset>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private IChangeBufferValue<GrassVisibleDistanceDescription> <GrassVisibleDistanceFactorPreset>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private IChangeBufferValue<WaterQualityPresetDescription> <WaterQualityPreset>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <ScreenSpaceReflections>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <AutoExposure>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <MotionBlur>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <UIBlur>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <FullScreen>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private IChangeBufferValue<String> <Resolution>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private IChangeBufferValue<SettingsQualityDescription> <GraphicsQuality>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private IChangeBufferValue<AnisotropicFiltering> <AnisotropicFiltering>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private IChangeBufferValue<Int32> <StreamingMipmapsMemoryBudget>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private IChangeBufferValue<GlobalTextureMipmapLimitSetting> <GlobalTextureMipmapLimit>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private IChangeBufferValue<RenderersCullingPresetDescription> <RenderersCullingPreset>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private IChangeBufferValue<AntialiasingDescription> <AntiAliasingMode>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private IChangeBufferValue<SystemChatSetting> <SystemChatOption>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <SystemChatShowServerMessages>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <SystemChatShowPartyMessages>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <SystemChatShowClanMessages>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <SystemChatShowBattleMessages>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <MarkChatsAsUnreadWhenANewMessageArrived>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <PlaySoundWhenANewMessageArrived>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <EnableBadWordsValidationFilter>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <ShowMiniChat>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private IChangeBufferValue<VoiceChatMode> <VoiceChatMode>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private IChangeBufferValue<Single> <VoiceChatOutputVolume>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private IChangeBufferValue<Single> <VoiceChatInputVolume>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <VoiceChatEchoCancellation>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <VoiceChatNoiseSuppression>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <VoiceChatAutoGain>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private IChangeBufferValue<String> <VoiceChatInputDevice>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <AutoApplyEnterToLocationInvite>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <AutoApplyBecomeRobberInvite>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <AutoApplyPoliceReinforcementInvite>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private IChangeBufferValue<PermittedSocialGroups> <PrivateChatAvailable>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private IChangeBufferValue<PermittedSocialGroups> <FriendRequests>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	private IChangeBufferValue<PermittedSocialGroups> <InvitationsToTheGroup>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private IChangeBufferValue<PermittedSocialGroups> <InvitationsToTheClan>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <StreamerMode>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private IChangeBufferValue<StreamerSoftware> <StreamerSoftware>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private IChangeBufferValue<String> <StreamerSoftwareIp>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private IChangeBufferValue<String> <StreamerSoftwarePort>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private IChangeBufferValue<String> <StreamerSoftwareSecret>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	private IChangeBufferValue<String> <StreamerSoftwareSourceName>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <StreamerBlockRealmMap>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <StreamerBlockBattleMap>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <StreamerBlockClan>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <StreamerBlockSwitchRealm>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <StreamerBlockLandOwnership>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private IChangeBufferValue<PerformanceInfoSettings> <PerformanceInfoSettings>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <PerformanceInfoFps>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <PerformanceInfoPing>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <PerformanceInfoPacketLoss>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <PerformanceNetStats>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <PerformanceNetGraph>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <InfoHints>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <PresentationDialog>k__BackingField; //Field offset: 0x2D8
	[CompilerGenerated]
	private IChangeBufferValue<String> <Controls>k__BackingField; //Field offset: 0x2E0
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <VehicleAimPointEnabled>k__BackingField; //Field offset: 0x2E8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <AimPointKickEnabled>k__BackingField; //Field offset: 0x2F0
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <IsAimAssistEnabled>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <IsAutoFireEnabled>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <IsAutoAimEnabled>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	private IChangeBufferValue<Boolean> <IsBattleAssistanceLawless>k__BackingField; //Field offset: 0x310

	public IChangeBufferValue<Boolean> AdditionalLights
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> AdditionalShadows
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> AimHolding
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IChangeBufferValue<Boolean> AimPointKickEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<AnisotropicFiltering> AnisotropicFiltering
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<AntialiasingDescription> AntiAliasingMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> AutoApplyBecomeRobberInvite
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> AutoApplyEnterToLocationInvite
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> AutoApplyPoliceReinforcementInvite
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> AutoExposure
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> CloseInfoDialogOnCameraMove
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IChangeBufferValue<String> Controls
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> CrouchHolding
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IChangeBufferValue<Boolean> DepthOfField
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Single> EffectsVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> EnableBadWordsValidationFilter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<FrameRateSetting> FrameRate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<PermittedSocialGroups> FriendRequests
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> FullScreen
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Single> GameMusicVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<GlobalTextureMipmapLimitSetting> GlobalTextureMipmapLimit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<SettingsQualityDescription> GraphicsQuality
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<GrassQualityPresetDescription> GrassQualityPreset
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<GrassVisibleDistanceDescription> GrassVisibleDistanceFactorPreset
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> HBAO
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> HDR
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<HelicopterInputSetting> HelicopterInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IChangeBufferValue<Boolean> InfoHints
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> InvertMouseY
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IChangeBufferValue<PermittedSocialGroups> InvitationsToTheClan
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<PermittedSocialGroups> InvitationsToTheGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> IsAimAssistEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> IsAutoAimEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> IsAutoFireEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> IsBattleAssistanceLawless
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> KeepAudioPlayingOnFocusLoss
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> KeyMarker3dInHud
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IChangeBufferValue<String> Localization
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IChangeBufferValue<Single> LODBias
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> LODCrossFade
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> MarkChatsAsUnreadWhenANewMessageArrived
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Single> MasterVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public IChangeBufferValue<Boolean> MotionBlur
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> PerformanceInfoFps
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> PerformanceInfoPacketLoss
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> PerformanceInfoPing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<PerformanceInfoSettings> PerformanceInfoSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> PerformanceNetGraph
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> PerformanceNetStats
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> PlaySoundWhenANewMessageArrived
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> Postprocessing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> PresentationDialog
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<PermittedSocialGroups> PrivateChatAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Single> RadioVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<RenderersCullingPresetDescription> RenderersCullingPreset
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Single> RenderScale
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<String> Resolution
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> ScreenSpaceReflections
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Single> Sensitivity
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IChangeBufferValue<Single> SensitivityAim
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IChangeBufferValue<ShadowQualityPresetDescription> ShadowsQualityPreset
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> ShowMiniChat
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> SoundIndications
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<SoundLocalizationDescription> SoundLocalization
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IChangeBufferValue<String> SoundOutputDevice
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IChangeBufferValue<Boolean> SprintHolding
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IChangeBufferValue<Boolean> StreamerBlockBattleMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> StreamerBlockClan
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> StreamerBlockLandOwnership
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> StreamerBlockRealmMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> StreamerBlockSwitchRealm
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> StreamerMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<StreamerSoftware> StreamerSoftware
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<String> StreamerSoftwareIp
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<String> StreamerSoftwarePort
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<String> StreamerSoftwareSecret
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<String> StreamerSoftwareSourceName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Int32> StreamingMipmapsMemoryBudget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<SystemChatSetting> SystemChatOption
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> SystemChatShowBattleMessages
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> SystemChatShowClanMessages
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> SystemChatShowPartyMessages
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> SystemChatShowServerMessages
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> UIBlur
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> UseAutoRepeat
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IChangeBufferValue<Boolean> VehicleAimPointEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> VoiceChatAutoGain
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> VoiceChatEchoCancellation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<String> VoiceChatInputDevice
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Single> VoiceChatInputVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<VoiceChatMode> VoiceChatMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> VoiceChatNoiseSuppression
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Single> VoiceChatOutputVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Single> VoicesVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<Boolean> VSync
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IChangeBufferValue<WaterQualityPresetDescription> WaterQualityPreset
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public GameSettingsModel() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_AdditionalLights() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_AdditionalShadows() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_AimHolding() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_AimPointKickEnabled() { }

	[CompilerGenerated]
	public IChangeBufferValue<AnisotropicFiltering> get_AnisotropicFiltering() { }

	[CompilerGenerated]
	public IChangeBufferValue<AntialiasingDescription> get_AntiAliasingMode() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_AutoApplyBecomeRobberInvite() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_AutoApplyEnterToLocationInvite() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_AutoApplyPoliceReinforcementInvite() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_AutoExposure() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_CloseInfoDialogOnCameraMove() { }

	[CompilerGenerated]
	public IChangeBufferValue<String> get_Controls() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_CrouchHolding() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_DepthOfField() { }

	[CompilerGenerated]
	public IChangeBufferValue<Single> get_EffectsVolume() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_EnableBadWordsValidationFilter() { }

	[CompilerGenerated]
	public IChangeBufferValue<FrameRateSetting> get_FrameRate() { }

	[CompilerGenerated]
	public IChangeBufferValue<PermittedSocialGroups> get_FriendRequests() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_FullScreen() { }

	[CompilerGenerated]
	public IChangeBufferValue<Single> get_GameMusicVolume() { }

	[CompilerGenerated]
	public IChangeBufferValue<GlobalTextureMipmapLimitSetting> get_GlobalTextureMipmapLimit() { }

	[CompilerGenerated]
	public IChangeBufferValue<SettingsQualityDescription> get_GraphicsQuality() { }

	[CompilerGenerated]
	public IChangeBufferValue<GrassQualityPresetDescription> get_GrassQualityPreset() { }

	[CompilerGenerated]
	public IChangeBufferValue<GrassVisibleDistanceDescription> get_GrassVisibleDistanceFactorPreset() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_HBAO() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_HDR() { }

	[CompilerGenerated]
	public IChangeBufferValue<HelicopterInputSetting> get_HelicopterInput() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_InfoHints() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_InvertMouseY() { }

	[CompilerGenerated]
	public IChangeBufferValue<PermittedSocialGroups> get_InvitationsToTheClan() { }

	[CompilerGenerated]
	public IChangeBufferValue<PermittedSocialGroups> get_InvitationsToTheGroup() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_IsAimAssistEnabled() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_IsAutoAimEnabled() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_IsAutoFireEnabled() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_IsBattleAssistanceLawless() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_KeepAudioPlayingOnFocusLoss() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_KeyMarker3dInHud() { }

	[CompilerGenerated]
	public IChangeBufferValue<String> get_Localization() { }

	[CompilerGenerated]
	public IChangeBufferValue<Single> get_LODBias() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_LODCrossFade() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_MarkChatsAsUnreadWhenANewMessageArrived() { }

	[CompilerGenerated]
	public IChangeBufferValue<Single> get_MasterVolume() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_MotionBlur() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_PerformanceInfoFps() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_PerformanceInfoPacketLoss() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_PerformanceInfoPing() { }

	[CompilerGenerated]
	public IChangeBufferValue<PerformanceInfoSettings> get_PerformanceInfoSettings() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_PerformanceNetGraph() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_PerformanceNetStats() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_PlaySoundWhenANewMessageArrived() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_Postprocessing() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_PresentationDialog() { }

	[CompilerGenerated]
	public IChangeBufferValue<PermittedSocialGroups> get_PrivateChatAvailable() { }

	[CompilerGenerated]
	public IChangeBufferValue<Single> get_RadioVolume() { }

	[CompilerGenerated]
	public IChangeBufferValue<RenderersCullingPresetDescription> get_RenderersCullingPreset() { }

	[CompilerGenerated]
	public IChangeBufferValue<Single> get_RenderScale() { }

	[CompilerGenerated]
	public IChangeBufferValue<String> get_Resolution() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_ScreenSpaceReflections() { }

	[CompilerGenerated]
	public IChangeBufferValue<Single> get_Sensitivity() { }

	[CompilerGenerated]
	public IChangeBufferValue<Single> get_SensitivityAim() { }

	[CompilerGenerated]
	public IChangeBufferValue<ShadowQualityPresetDescription> get_ShadowsQualityPreset() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_ShowMiniChat() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_SoundIndications() { }

	[CompilerGenerated]
	public IChangeBufferValue<SoundLocalizationDescription> get_SoundLocalization() { }

	[CompilerGenerated]
	public IChangeBufferValue<String> get_SoundOutputDevice() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_SprintHolding() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_StreamerBlockBattleMap() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_StreamerBlockClan() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_StreamerBlockLandOwnership() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_StreamerBlockRealmMap() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_StreamerBlockSwitchRealm() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_StreamerMode() { }

	[CompilerGenerated]
	public IChangeBufferValue<StreamerSoftware> get_StreamerSoftware() { }

	[CompilerGenerated]
	public IChangeBufferValue<String> get_StreamerSoftwareIp() { }

	[CompilerGenerated]
	public IChangeBufferValue<String> get_StreamerSoftwarePort() { }

	[CompilerGenerated]
	public IChangeBufferValue<String> get_StreamerSoftwareSecret() { }

	[CompilerGenerated]
	public IChangeBufferValue<String> get_StreamerSoftwareSourceName() { }

	[CompilerGenerated]
	public IChangeBufferValue<Int32> get_StreamingMipmapsMemoryBudget() { }

	[CompilerGenerated]
	public IChangeBufferValue<SystemChatSetting> get_SystemChatOption() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_SystemChatShowBattleMessages() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_SystemChatShowClanMessages() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_SystemChatShowPartyMessages() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_SystemChatShowServerMessages() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_UIBlur() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_UseAutoRepeat() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_VehicleAimPointEnabled() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_VoiceChatAutoGain() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_VoiceChatEchoCancellation() { }

	[CompilerGenerated]
	public IChangeBufferValue<String> get_VoiceChatInputDevice() { }

	[CompilerGenerated]
	public IChangeBufferValue<Single> get_VoiceChatInputVolume() { }

	[CompilerGenerated]
	public IChangeBufferValue<VoiceChatMode> get_VoiceChatMode() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_VoiceChatNoiseSuppression() { }

	[CompilerGenerated]
	public IChangeBufferValue<Single> get_VoiceChatOutputVolume() { }

	[CompilerGenerated]
	public IChangeBufferValue<Single> get_VoicesVolume() { }

	[CompilerGenerated]
	public IChangeBufferValue<Boolean> get_VSync() { }

	[CompilerGenerated]
	public IChangeBufferValue<WaterQualityPresetDescription> get_WaterQualityPreset() { }

	[CompilerGenerated]
	public void set_AdditionalLights(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_AdditionalShadows(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_AimHolding(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_AimPointKickEnabled(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_AnisotropicFiltering(IChangeBufferValue<AnisotropicFiltering> value) { }

	[CompilerGenerated]
	public void set_AntiAliasingMode(IChangeBufferValue<AntialiasingDescription> value) { }

	[CompilerGenerated]
	public void set_AutoApplyBecomeRobberInvite(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_AutoApplyEnterToLocationInvite(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_AutoApplyPoliceReinforcementInvite(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_AutoExposure(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_CloseInfoDialogOnCameraMove(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_Controls(IChangeBufferValue<String> value) { }

	[CompilerGenerated]
	public void set_CrouchHolding(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_DepthOfField(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_EffectsVolume(IChangeBufferValue<Single> value) { }

	[CompilerGenerated]
	public void set_EnableBadWordsValidationFilter(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_FrameRate(IChangeBufferValue<FrameRateSetting> value) { }

	[CompilerGenerated]
	public void set_FriendRequests(IChangeBufferValue<PermittedSocialGroups> value) { }

	[CompilerGenerated]
	public void set_FullScreen(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_GameMusicVolume(IChangeBufferValue<Single> value) { }

	[CompilerGenerated]
	public void set_GlobalTextureMipmapLimit(IChangeBufferValue<GlobalTextureMipmapLimitSetting> value) { }

	[CompilerGenerated]
	public void set_GraphicsQuality(IChangeBufferValue<SettingsQualityDescription> value) { }

	[CompilerGenerated]
	public void set_GrassQualityPreset(IChangeBufferValue<GrassQualityPresetDescription> value) { }

	[CompilerGenerated]
	public void set_GrassVisibleDistanceFactorPreset(IChangeBufferValue<GrassVisibleDistanceDescription> value) { }

	[CompilerGenerated]
	public void set_HBAO(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_HDR(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_HelicopterInput(IChangeBufferValue<HelicopterInputSetting> value) { }

	[CompilerGenerated]
	public void set_InfoHints(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_InvertMouseY(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_InvitationsToTheClan(IChangeBufferValue<PermittedSocialGroups> value) { }

	[CompilerGenerated]
	public void set_InvitationsToTheGroup(IChangeBufferValue<PermittedSocialGroups> value) { }

	[CompilerGenerated]
	public void set_IsAimAssistEnabled(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_IsAutoAimEnabled(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_IsAutoFireEnabled(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_IsBattleAssistanceLawless(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_KeepAudioPlayingOnFocusLoss(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_KeyMarker3dInHud(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_Localization(IChangeBufferValue<String> value) { }

	[CompilerGenerated]
	public void set_LODBias(IChangeBufferValue<Single> value) { }

	[CompilerGenerated]
	public void set_LODCrossFade(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_MarkChatsAsUnreadWhenANewMessageArrived(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_MasterVolume(IChangeBufferValue<Single> value) { }

	[CompilerGenerated]
	public void set_MotionBlur(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_PerformanceInfoFps(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_PerformanceInfoPacketLoss(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_PerformanceInfoPing(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_PerformanceInfoSettings(IChangeBufferValue<PerformanceInfoSettings> value) { }

	[CompilerGenerated]
	public void set_PerformanceNetGraph(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_PerformanceNetStats(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_PlaySoundWhenANewMessageArrived(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_Postprocessing(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_PresentationDialog(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_PrivateChatAvailable(IChangeBufferValue<PermittedSocialGroups> value) { }

	[CompilerGenerated]
	public void set_RadioVolume(IChangeBufferValue<Single> value) { }

	[CompilerGenerated]
	public void set_RenderersCullingPreset(IChangeBufferValue<RenderersCullingPresetDescription> value) { }

	[CompilerGenerated]
	public void set_RenderScale(IChangeBufferValue<Single> value) { }

	[CompilerGenerated]
	public void set_Resolution(IChangeBufferValue<String> value) { }

	[CompilerGenerated]
	public void set_ScreenSpaceReflections(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_Sensitivity(IChangeBufferValue<Single> value) { }

	[CompilerGenerated]
	public void set_SensitivityAim(IChangeBufferValue<Single> value) { }

	[CompilerGenerated]
	public void set_ShadowsQualityPreset(IChangeBufferValue<ShadowQualityPresetDescription> value) { }

	[CompilerGenerated]
	public void set_ShowMiniChat(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_SoundIndications(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_SoundLocalization(IChangeBufferValue<SoundLocalizationDescription> value) { }

	[CompilerGenerated]
	public void set_SoundOutputDevice(IChangeBufferValue<String> value) { }

	[CompilerGenerated]
	public void set_SprintHolding(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_StreamerBlockBattleMap(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_StreamerBlockClan(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_StreamerBlockLandOwnership(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_StreamerBlockRealmMap(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_StreamerBlockSwitchRealm(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_StreamerMode(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_StreamerSoftware(IChangeBufferValue<StreamerSoftware> value) { }

	[CompilerGenerated]
	public void set_StreamerSoftwareIp(IChangeBufferValue<String> value) { }

	[CompilerGenerated]
	public void set_StreamerSoftwarePort(IChangeBufferValue<String> value) { }

	[CompilerGenerated]
	public void set_StreamerSoftwareSecret(IChangeBufferValue<String> value) { }

	[CompilerGenerated]
	public void set_StreamerSoftwareSourceName(IChangeBufferValue<String> value) { }

	[CompilerGenerated]
	public void set_StreamingMipmapsMemoryBudget(IChangeBufferValue<Int32> value) { }

	[CompilerGenerated]
	public void set_SystemChatOption(IChangeBufferValue<SystemChatSetting> value) { }

	[CompilerGenerated]
	public void set_SystemChatShowBattleMessages(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_SystemChatShowClanMessages(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_SystemChatShowPartyMessages(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_SystemChatShowServerMessages(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_UIBlur(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_UseAutoRepeat(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_VehicleAimPointEnabled(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_VoiceChatAutoGain(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_VoiceChatEchoCancellation(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_VoiceChatInputDevice(IChangeBufferValue<String> value) { }

	[CompilerGenerated]
	public void set_VoiceChatInputVolume(IChangeBufferValue<Single> value) { }

	[CompilerGenerated]
	public void set_VoiceChatMode(IChangeBufferValue<VoiceChatMode> value) { }

	[CompilerGenerated]
	public void set_VoiceChatNoiseSuppression(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_VoiceChatOutputVolume(IChangeBufferValue<Single> value) { }

	[CompilerGenerated]
	public void set_VoicesVolume(IChangeBufferValue<Single> value) { }

	[CompilerGenerated]
	public void set_VSync(IChangeBufferValue<Boolean> value) { }

	[CompilerGenerated]
	public void set_WaterQualityPreset(IChangeBufferValue<WaterQualityPresetDescription> value) { }

}

