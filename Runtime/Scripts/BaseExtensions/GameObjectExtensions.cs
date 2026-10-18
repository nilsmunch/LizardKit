using UnityEngine;

namespace LizardKit.BaseExtensions
{
    public static class GameObjectExtensions
    {
        public static void ClearChildren(this GameObject go, bool immediate = false)
        {
            if (!go) return;

            go.transform.ClearChildren(immediate);
        }

        public static void ClearChildrenExcept(
            this GameObject go,
            GameObject skip,
            bool immediate = false)
        {
            if (!go) return;

            go.transform.ClearChildrenExcept(skip, immediate);
        }

        public static void ClearChildrenExcept(
            this GameObject go,
            GameObject[] skipArray,
            bool immediate = false)
        {
            if (!go) return;

            go.transform.ClearChildrenExcept(skipArray, immediate);
        }

        public static void ClearChildren(this Transform transform, bool immediate = false)
        {
            if (!transform) return;

            for (var i = transform.childCount - 1; i >= 0; i--)
            {
                DestroyChild(transform.GetChild(i).gameObject, immediate);
            }
        }

        public static void ClearChildrenExcept(
            this Transform transform,
            GameObject skip,
            bool immediate = false)
        {
            if (!transform) return;

            for (var i = transform.childCount - 1; i >= 0; i--)
            {
                var child = transform.GetChild(i).gameObject;

                if (child == skip)
                    continue;

                DestroyChild(child, immediate);
            }
        }

        public static void ClearChildrenExcept(
            this Transform transform,
            GameObject[] skipArray,
            bool immediate = false)
        {
            if (!transform) return;

            for (var i = transform.childCount - 1; i >= 0; i--)
            {
                var child = transform.GetChild(i).gameObject;

                if (skipArray != null && System.Array.IndexOf(skipArray, child) >= 0)
                    continue;

                DestroyChild(child, immediate);
            }
        }

        private static void DestroyChild(GameObject child, bool immediate)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying && immediate)
                Object.DestroyImmediate(child);
            else
#endif
                Object.Destroy(child);
        }
    }
}