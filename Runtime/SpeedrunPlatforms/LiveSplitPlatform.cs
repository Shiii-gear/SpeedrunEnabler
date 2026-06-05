using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace SpeedrunEnabler.Runtime
{
    public class LiveSplitPlatform : ISpeedrunPlatform
    {
        private SpeedrunEnablerSettings _settings;

        private TcpClient _client;
        private NetworkStream _stream;

        private const float minimumSyncInterval = 0.066f;
        private float _lastSyncRealTime = 0f;

        public void Initialize(SpeedrunEnablerSettings settings)
        {
            _settings = settings;
            _ = HandleConnectionAsync();
        }
        public void Shutdown()
        {
            if (_stream != null) _stream.Close();
            if (_client != null) _client.Close();
        }

        public void SendCommand(string command)
        {
            if (_client != null && _client.Connected && _stream != null)
            {
                try
                {
                    byte[] data = Encoding.UTF8.GetBytes(command + "\r\n");
                    _stream.Write(data, 0, data.Length);
                }
                catch (Exception)
                {
                    _client.Close();
                }
            }
        }

        public void SyncIngameTime(double gameTime)
        {
            if (Time.unscaledTime - _lastSyncRealTime < minimumSyncInterval) return;
            _lastSyncRealTime = Time.unscaledTime;

            System.TimeSpan timeSpan = System.TimeSpan.FromSeconds(gameTime);
            string formattedTime = timeSpan.ToString(@"hh\:mm\:ss\.fff");

            SendCommand($"setgametime {formattedTime}");
        }


        private async Task HandleConnectionAsync()
        {
            while (true)
            {
                if (_client == null || !_client.Connected)
                {
                    try
                    {
                        _client = new TcpClient();

                        await _client.ConnectAsync(_settings.LiveSplitIP, _settings.LiveSplitPort);
                        _stream = _client.GetStream();

                        Debug.Log("SpeedrunEnabler : Connecté à LiveSplit Server !");

                        SendCommand("switchto gametime");
                        SendCommand("alwayspausegametime");
                    }
                    catch (Exception)
                    {

                    }
                }

                await Task.Delay(5000); // 5s between connection attempts
            }
        }
    }
}
