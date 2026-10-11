using UnityEngine;

namespace LizardKit.Settings
{
    public class GameSettingsPreconfigure : MonoBehaviour
    {
        private void Awake()
        {
            CheckAllConfigurations();
        }

        public static void CheckAllConfigurations()
        {
            var behaviours = FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            foreach (var behaviour in behaviours)
            {
                if (behaviour is IGameSetting setting)
                {
                    setting.Preconfigure();
                }
            }
        }
    }
}