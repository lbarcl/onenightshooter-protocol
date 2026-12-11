using System;
using System.IO;
using System.Runtime.InteropServices;
using Riptide;

namespace OneNightShooter.Protocol.Messages
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct HandshakeRequest
    {
        public short VersionMajor;
        public short VersionMinor;
        public short VersionPatch;

        public DateTimeOffset LocalTimeZone;

        public Message Serialize(MessageSendMode? sendMode = null)
        {
            if (sendMode.HasValue && sendMode != MessageSendMode.Reliable &&
                sendMode != MessageSendMode.Unreliable)
                throw new ArgumentOutOfRangeException(nameof(sendMode));

            var msg = sendMode.HasValue
                ? Message.Create(sendMode.Value, RelayMessageId.HandshakeRequest)
                : Message.Create();
            try
            {
                msg.AddShort(VersionMajor);
                msg.AddShort(VersionMinor);
                msg.AddShort(VersionPatch);
                msg.AddLong(LocalTimeZone.Ticks);
                msg.AddShort((short)LocalTimeZone.Offset.TotalMinutes);
                return msg;
            }
            catch
            {
                msg.Release();
                throw;
            }
        }

        public static HandshakeRequest Deserialize(Message message)
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));
            if (message.UnreadBits < 16 * 8)
                throw new InvalidDataException("HandshakeRequest requires 16 payload bytes.");

            var req = new HandshakeRequest();
            req.VersionMajor = message.GetShort();
            req.VersionMinor = message.GetShort();
            req.VersionPatch = message.GetShort();
            long ticks = message.GetLong();
            short offsetMinutes = message.GetShort();
            try
            {
                req.LocalTimeZone = new DateTimeOffset(ticks, TimeSpan.FromMinutes(offsetMinutes));
            }
            catch (ArgumentException ex)
            {
                throw new InvalidDataException("Invalid handshake timestamp or UTC offset.", ex);
            }
            return req;
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct HandshakeResponse
    {
        public StatusCodes StatusCode;

        public Message Serialize(MessageSendMode? sendMode = null)
        {
            if (sendMode.HasValue && sendMode != MessageSendMode.Reliable &&
                sendMode != MessageSendMode.Unreliable)
                throw new ArgumentOutOfRangeException(nameof(sendMode));

            var msg = sendMode.HasValue
                ? Message.Create(sendMode.Value, RelayMessageId.HandshakeResponse)
                : Message.Create();
            try
            {
                msg.AddInt((int)StatusCode);
                return msg;
            }
            catch
            {
                msg.Release();
                throw;
            }
        }

        public static HandshakeResponse Deserialize(Message message)
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));
            if (message.UnreadBits < 4 * 8)
                throw new InvalidDataException("HandshakeResponse requires 4 payload bytes.");

            return new HandshakeResponse { StatusCode = (StatusCodes)message.GetInt() };
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct AuthenticationRequest
    {
        // TO:DO

        public Message Serialize(MessageSendMode? sendMode = null)
        {
            if (sendMode.HasValue && sendMode != MessageSendMode.Reliable &&
                sendMode != MessageSendMode.Unreliable)
                throw new ArgumentOutOfRangeException(nameof(sendMode));

            return sendMode.HasValue
                ? Message.Create(sendMode.Value, RelayMessageId.AuthenticateRequest)
                : Message.Create();
        }

        public static AuthenticationRequest Deserialize(Message message)
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));

            return new AuthenticationRequest();
        }
    }
    
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct AuthenticationResponse
    {
        public StatusCodes StatusCode;

        public Message Serialize(MessageSendMode? sendMode = null)
        {
            if (sendMode.HasValue && sendMode != MessageSendMode.Reliable &&
                sendMode != MessageSendMode.Unreliable)
                throw new ArgumentOutOfRangeException(nameof(sendMode));

            var msg = sendMode.HasValue
                ? Message.Create(sendMode.Value, RelayMessageId.AuthenticateResponse)
                : Message.Create();
            try
            {
                msg.AddInt((int)StatusCode);
                return msg;
            }
            catch
            {
                msg.Release();
                throw;
            }
        }

        public static AuthenticationResponse Deserialize(Message message)
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));
            if (message.UnreadBits < 4 * 8)
                throw new InvalidDataException("AuthenticationResponse requires 4 payload bytes.");

            return new AuthenticationResponse { StatusCode = (StatusCodes)message.GetInt() };
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct DisconnectNotice
    {
        public Guid UserId;

        public Message Serialize(MessageSendMode? sendMode = null)
        {
            if (sendMode.HasValue && sendMode != MessageSendMode.Reliable &&
                sendMode != MessageSendMode.Unreliable)
                throw new ArgumentOutOfRangeException(nameof(sendMode));

            var msg = sendMode.HasValue
                ? Message.Create(sendMode.Value, RelayMessageId.DisconnectNotice)
                : Message.Create();
            try
            {
                msg.AddBytes(UserId.ToByteArray(), false);
                return msg;
            }
            catch
            {
                msg.Release();
                throw;
            }
        }

        public static DisconnectNotice Deserialize(Message message)
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));
            if (message.UnreadBits < 16 * 8)
                throw new InvalidDataException("DisconnectNotice requires 16 payload bytes.");

            return new DisconnectNotice { UserId = new Guid(message.GetBytes(16)) };
        }
    }
}