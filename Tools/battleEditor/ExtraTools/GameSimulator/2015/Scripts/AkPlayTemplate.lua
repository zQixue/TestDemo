-- Global variables
g_bCarIsRunning = false
g_bEffectState = true
g_materialIndex = 1
g_materialTable = {"Gravel","Metal","Dirt"}

g_playDone = false
function IntegrationDemoGameLoop()
	fDeltaFramesMs = 1/kFramerate * 1000 -- approximate time between frames, in ms
	local markersPlayingID = AK.SoundEngine.PostEvent( "{{event}}", MAIN_GAME_OBJECT,  AK_EndOfEvent , "EventCallBackFunction", 0 )
    while( not AkEscapeLoopCondition() and not g_playDone) do
		-- HandleInput()
		
		AK.SoundEngine.RenderAudio()
		AkLuaGameEngine.Render()
        AkLuaGameEngine.ExecuteBankCallbacks()
        AkLuaGameEngine.ExecuteEventCallbacks()
		AkButtonCleanUp()
		os.sleep( fDeltaFramesMs )
	end
end

function EventCallBackFunction( in_callbackType, in_data )
	-- See AkPostEventCallBackFunction() in audiokinetic/AkLuaFramework.lua for more details
	if ( in_callbackType == AK_EndOfEvent ) then
		print( "+--------------- End ----------------+" )
		print( "" )
		g_playDone = true
	end
end



-- *********
-- Script
-- *********
function RunScript()
    -- print( string.format( "Input frames per second: %s", kFramerate ) )
    -- if( AK_LUA_RELEASE ) then
    --     print( "Not using communication" )
    -- else
    --     print( "Using communication" )
    -- end

    AkInitSE()
    AkRegisterPlugIns()
	
    -- if( not AK_LUA_RELEASE ) then
    --     AkInitComm()
    --     if( kConnectToWwise ) then
    --         print( string.format( "You have %s ms to connect to Wwise.", kTimeToConnect ) )
    --         AkRunGameLoopForPeriod( kTimeToConnect )
    --     end
    -- end
	
	-- Set the project's base and language-specific paths:
	langSpecific = "{{language}}"
    if AK_PLATFORM_PC or AK_PLATFORM_MAC then
		-- local demoPath = "/WWiseSDK/samples/IntegrationDemo/WwiseProject/GeneratedSoundBanks/" .. AK_PLATFORM_NAME .. "/"		
		-- basePath =  LUA_EXECUTABLE_DIR .. "/../../../../../../../../"
		basePath = "{{basePath}}"--basePath .. demoPath
    end
	result = g_lowLevelIO["Default"]:SetBasePath( basePath ) -- g_lowLevelIO is defined by audiokinetic\AkLuaFramework.lua
	assert( result == AK_Success, "Base path set error" )
	result = AK.StreamMgr.SetCurrentLanguage( langSpecific )
	assert( result == AK_Success, "Language set error" )	
	
	-- Load banks:
	dummyBankID = 0 --Not used.
    result, dummyBankID = AK.SoundEngine.LoadBank( "Init.bnk", AK_DEFAULT_POOL_ID, dummyBankID )
    assert( result == AK_Success, "Error loading bank Init.bnk" )
    result, dummyBankID = AK.SoundEngine.LoadBank( "{{bank}}", AK_DEFAULT_POOL_ID, dummyBankID )
    assert( result == AK_Success, "Error loading bank Car.bnk" )
	
    result = AK.SoundEngine.RegisterGameObj( MAIN_GAME_OBJECT, "LuaGameObject" )
    assert( result == AK_Success, "Register game object error" )
	
	result = AK.SoundEngine.SetActiveListeners( MAIN_GAME_OBJECT, 0x1 );
    assert( result == AK_Success, "Error setting object's active listeners" )

	nRTPC_Effect = RTPC_EFFECT_MAX
    result = AK.SoundEngine.SetRTPCValue( "Enable_Effect", nRTPC_Effect, AK_INVALID_GAME_OBJECT )
    assert( result == AK_Success, "Set RTPC error" )
	
	nRTPC_RPM = RTPC_RPM_MIN
    result = AK.SoundEngine.SetRTPCValue( "RPM", nRTPC_RPM, MAIN_GAME_OBJECT )
    assert( result == AK_Success, "Set RTPC error" )

	result = AK.SoundEngine.SetSwitch( "Surface", "Gravel", MAIN_GAME_OBJECT )
	assert( result == AK_Success, "Set switch error" )
	
	
    IntegrationDemoGameLoop()
	AkStop()
end

-- ****************
-- Executed commands
-- ****************
MAIN_GAME_OBJECT = 3
RTPC_EFFECT_MIN = 0
RTPC_EFFECT_MAX = 100
RTPC_RPM_MIN = 1000
RTPC_RPM_MAX = 10000
RunScript()