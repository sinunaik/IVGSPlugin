using System;
using System.IO;
using System.IO.Pipes;
using System.Text;

namespace IVGSPlugin.Communication
{
    internal class PipeClient : IDisposable
    {
        private readonly string _pipeName;
        private NamedPipeClientStream _pipe;

        public PipeClient(string pipeName)
        {
            _pipeName = pipeName;
        }

        public bool Connect(int timeout = 5000)
        {
            try
            {
                _pipe = new NamedPipeClientStream(
                    ".",
                    _pipeName,
                    PipeDirection.InOut,
                    PipeOptions.None);

                _pipe.Connect(timeout);

                return _pipe.IsConnected;
            }
            catch
            {
                return false;
            }
        }

        public string SendCommand(string command)
        {
            if (_pipe == null || !_pipe.IsConnected)
                throw new InvalidOperationException("Pipe is not connected.");

            byte[] data = Encoding.UTF8.GetBytes(command + Environment.NewLine);

            _pipe.Write(data, 0, data.Length);
            _pipe.Flush();

            using (StreamReader reader = new StreamReader(_pipe))
            {
                return reader.ReadLine() ?? "";
            }
        }

        public void Disconnect()
        {
            _pipe?.Dispose();
            _pipe = null;
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}