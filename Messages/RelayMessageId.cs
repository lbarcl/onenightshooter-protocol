namespace OneNightShooter.Protocol.Messages
{
    public enum RelayMessageId : ushort
    {
        // Connection Management
        HandshakeRequest           = 1,
        HandshakeResponse          = 2,
        AuthenticateRequest        = 3,
        AuthenticateResponse       = 4,
        DisconnectNotice           = 5,
        ErrorResponse              = 6, // Unimplamented
        ReconnectRequest           = 7, // Unimplamented
        ReconnectResponse          = 8, // Unimplamented

        // Room Management
        CreateRoomRequest          = 100,
        CreateRoomResponse         = 101,
        JoinRoomRequest            = 102,
        JoinRoomResponse           = 103,
        LeaveRoomRequest           = 104,
        LeaveRoomResponse          = 105,
        RoomListRequest            = 106,
        RoomListResponse           = 107,
        RoomInfoRequest            = 108,
        RoomInfoResponse           = 109,
        RoomMemberJoined           = 110,
        RoomMemberLeft             = 111,
        RoomMemberDisconnected     = 112,
        RoomMemberReconnected      = 113,
        RoomSettingsRequest        = 114,
        RoomSettingsUpdated        = 115,
        KickMemberRequest          = 116,
        MemberKicked               = 117,
        CloseRoomRequest           = 118,
        RoomClosed                 = 119,
        RoomReadyStateRequest      = 120,
        RoomReadyStateUpdated      = 121,
        RoomHostChanged            = 122,
        RoomStateUpdated           = 123,

        // Gameplay Packet Routing
        ForwardToHost              = 200,
        ForwardToClient            = 201,
        ForwardToAllClients        = 202,
        ReceiveFromHost            = 203,
        ReceiveFromClient          = 204,
        ForwardToMultipleClients   = 205,
        RoutingError               = 206,

        // Game Session Management
        CreateSessionRequest       = 300,
        CreateSessionResponse      = 301,
        SessionCreated             = 302,
        SessionInfoRequest         = 303,
        SessionInfoResponse        = 304,
        SessionLoadWorld           = 305,
        SessionClientReady         = 306,
        SessionHostReady           = 307,
        StartSessionRequest        = 308,
        SessionStarted             = 309,
        PauseSessionRequest        = 310,
        SessionPaused              = 311,
        ResumeSessionRequest       = 312,
        SessionResumed             = 313,
        EndSessionRequest          = 314,
        SessionEnded               = 315,
        SessionStateUpdated        = 316,
        SessionPlayerJoined        = 317,
        SessionPlayerLeft          = 318,
        SessionAborted             = 319,
        SessionError               = 320,
        SessionPlayerDisconnected  = 321,
        SessionPlayerReconnected   = 322,

        // Host Migration (Reserved)
        HostMigrationStarted       = 1200,
        HostMigrationReady         = 1201,
        HostMigrationCompleted     = 1202,
        HostMigrationFailed        = 1203,

        // Diagnostics
        RelayStatusRequest         = 1300,
        RelayStatusResponse        = 1301
    }
}