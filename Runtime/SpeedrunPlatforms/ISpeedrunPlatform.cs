namespace SpeedrunEnabler.Runtime
{
    public interface ISpeedrunPlatform
    {
        public void Initialize(SpeedrunEnablerSettings settings);
        public void Shutdown();
        public void SendCommand(string command);
        public void SyncIngameTime(double seconds);
    }
}