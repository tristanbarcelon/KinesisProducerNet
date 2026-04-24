using System;
using System.IO;

namespace KinesisProducerNet
{
    public class StreamBuffer
    {
        private readonly Stream ioStream;

        public StreamBuffer(Stream ioStream)
        {
            this.ioStream = ioStream;
        }

        public byte[] ReadBuffer()
        {
            var len = 0;
            for (var i = 0; i < 4; i++)
            {
                var nextByte = ioStream.ReadByte();
                if (nextByte < 0)
                {
                    throw new EndOfStreamException("Unexpected end of stream while reading frame length.");
                }

                len = len * 256 + nextByte;
            }

            var inBuffer = new byte[len];
            var offset = 0;
            while (offset < len)
            {
                var read = ioStream.Read(inBuffer, offset, len - offset);
                if (read == 0)
                {
                    throw new EndOfStreamException("Unexpected end of stream while reading frame payload.");
                }

                offset += read;
            }

            return inBuffer;
        }

        public int WriteBuffer(byte[] outBuffer)
        {
            var len = outBuffer.Length;
            var lenBytes = BitConverter.GetBytes(len);
            for (int i = 3; i >= 0; i--)
            {
                ioStream.WriteByte(lenBytes[i]);
            }

            ioStream.Write(outBuffer, 0, len);
            ioStream.Flush();

            return outBuffer.Length + 4;
        }
    }
}