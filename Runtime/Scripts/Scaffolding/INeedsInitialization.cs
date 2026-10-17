using UnityEngine;

namespace LizardKit.Scaffolding
{
    public interface INeedsInitialization
    {
        void Initialize();
    }

    public static class InitializationUtil
    {
        public static void InitializeAll()
        {
            var behaviours = GameObject.FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

            foreach (var behaviour in behaviours)
            {
                if (behaviour is INeedsInitialization initializable)
                    initializable.Initialize();
            }
        }
    }
}