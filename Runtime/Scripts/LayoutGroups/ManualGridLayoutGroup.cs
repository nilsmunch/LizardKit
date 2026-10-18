using UnityEngine;
using UnityEngine.UI;

namespace LizardKit.UI
{
    [AddComponentMenu("Layout/Manual Grid Layout Group")]
    public class ManualGridLayoutGroup : GridLayoutGroup
    {
        [SerializeField]
        private bool resizeHeight = true;

        [SerializeField]
        private bool resizeWidth = false;

        private bool _allowRebuild;

        public void Rebuild()
        {
            _allowRebuild = true;

            // Calculate the grid.
            CalculateLayoutInputHorizontal();
            CalculateLayoutInputVertical();

            // Position children.
            SetLayoutHorizontal();
            SetLayoutVertical();

            // Replace ContentSizeFitter functionality.
            var rect = transform as RectTransform;

            if (rect)
            {
                if (resizeWidth)
                    rect.SetSizeWithCurrentAnchors(
                        RectTransform.Axis.Horizontal,
                        preferredWidth
                    );

                if (resizeHeight)
                    rect.SetSizeWithCurrentAnchors(
                        RectTransform.Axis.Vertical,
                        preferredHeight
                    );
            }

            _allowRebuild = false;
        }

        public override void CalculateLayoutInputHorizontal()
        {
            if (!_allowRebuild)
                return;

            base.CalculateLayoutInputHorizontal();
        }

        public override void CalculateLayoutInputVertical()
        {
            if (!_allowRebuild)
                return;

            base.CalculateLayoutInputVertical();
        }

        public override void SetLayoutHorizontal()
        {
            if (!_allowRebuild)
                return;

            base.SetLayoutHorizontal();
        }

        public override void SetLayoutVertical()
        {
            if (!_allowRebuild)
                return;

            base.SetLayoutVertical();
        }

#if UNITY_EDITOR
        [ContextMenu("Rebuild Grid")]
        private void RebuildFromInspector()
        {
            Rebuild();
        }
#endif
    }
}