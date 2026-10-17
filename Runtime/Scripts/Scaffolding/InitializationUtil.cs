using UnityEngine;

namespace LizardKit.Scaffolding
{
    public static class InitializationUtil
    {
        public static void InitializeAll()
        {
            var behaviours = Object.FindObjectsByType<MonoBehaviour>(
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