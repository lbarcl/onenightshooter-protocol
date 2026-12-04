using System;
using System.IO;
using System.Runtime.InteropServices;

namespace OneNightShooter.Protocol
{
    public static class Message
    {
        private static class StructInfo<T> where T : unmanaged
        {
            public static readonly int Size =
                MemoryMarshal.AsBytes(new T[1].AsSpan()).Length;
        }

        public static Riptide.Message Serializer<T>(
            T obj,
            ushort messageId,
            Riptide.MessageSendMode mode)
            where T : unmanaged
        {
            EnsureByteOrder();

            // Yapının bellekteki gösterimini bağımsız diziye kopyala.
            ReadOnlySpan<T> valueSpan =
                MemoryMarshal.CreateReadOnlySpan(ref obj, 1);

            byte[] bytes = MemoryMarshal.AsBytes(valueSpan).ToArray();

            var message = Riptide.Message.Create(mode, messageId);

            try
            {
                // Uzunluk eklenmez; alıcı boyutu yapı türünden bilir.
                message.AddBytes(bytes, false);
                return message;
            }
            catch
            {
                message.Release();
                throw;
            }
        }

        public static T Deserializer<T>(Riptide.Message message)
            where T : unmanaged
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));

            EnsureByteOrder();

            int size = StructInfo<T>.Size;

            if (message.UnreadBits < size * 8)
            {
                throw new InvalidDataException(
                    $"Yetersiz veri: {size} bayt gerekli.");
            }

            byte[] bytes = message.GetBytes(size);

            return MemoryMarshal.Read<T>(bytes.AsSpan());
        }

        private static void EnsureByteOrder()
        {
            if (!BitConverter.IsLittleEndian)
            {
                throw new PlatformNotSupportedException(
                    "Küçük anlamlı bayt önce sıralaması gerekli.");
            }
        }
    }
}