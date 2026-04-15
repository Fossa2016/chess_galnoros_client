namespace Core
{
    using System.Collections;
    using UnityEngine;
    using UnityEngine.UI;

    public static class AdditionalFunctions
    {
        public static void RefreshLayoutForGroups(MonoBehaviour owner, HorizontalOrVerticalLayoutGroup layoutGroup)
        {
            owner.StartCoroutine(RefreshLayout(layoutGroup));
        }

        private static IEnumerator RefreshLayout(HorizontalOrVerticalLayoutGroup layoutGroup)
        {
            layoutGroup.spacing += 0.01f;

            Canvas.ForceUpdateCanvases();

            yield return null;

            layoutGroup.spacing -= 0.01f;

            Canvas.ForceUpdateCanvases();
        }

        public static bool IsVisible(Camera cam, Vector3 worldPos)
        {
            Vector3 vp = cam.WorldToViewportPoint(worldPos);

            return vp.z > 0 &&
                   vp.x >= 0 && vp.x <= 1 &&
                   vp.y >= 0 && vp.y <= 1;
        }
    }
}