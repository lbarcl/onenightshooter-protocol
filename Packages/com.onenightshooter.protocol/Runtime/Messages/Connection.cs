using System;
using System.Runtime.InteropServices;

namespace OneNightShooter.Protocol.Messages
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct HandshakeRequest
    {
        public short VersionMajor;
        public short VersionMinor;
        public short VersionPatch;

        public DateTimeOffset LocalTimeZone;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct HandshakeResponse
    {
        public StatusCodes StatusCode;
        public string Message;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct AuthenticationRequest
    {
        public Guid UserId;
        public string AuthenticationToken;
    }
    
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct AuthenticationResponse 
    {
        public StatusCodes StatusCode;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct DisconnectNotice
    {
        public Guid UserId;
    }
}