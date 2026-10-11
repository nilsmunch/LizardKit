namespace LizardKit.Settings
{
    public interface IGameSetting
    {
        public string PlayerPrefKey();
        public void Preconfigure();
    }
}