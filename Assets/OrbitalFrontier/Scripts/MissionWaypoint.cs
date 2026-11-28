using TMPro;
using UnityEngine;

namespace OrbitalFrontier
{
    public sealed class MissionWaypoint : MonoBehaviour
    {
        public Transform target;
        public Transform player;
        public Camera view;
        public Canvas canvas;
        public TMP_Text marker;
        public string destinationName;
        float nextRefresh;

        void LateUpdate()
        {
            if (Time.unscaledTime < nextRefresh) return;
            nextRefresh = Time.unscaledTime + .1f;
            if (target == null || player == null || marker == null || canvas == null)
            {
                if (marker != null) marker.gameObject.SetActive(false);
                return;
            }
            if (view == null) view = Camera.main;
            if (view == null) return;
            Vector3 screen = view.WorldToScreenPoint(target.position + Vector3.up * 2f);
            bool visible = screen.z > 0;
            marker.gameObject.SetActive(visible);
            if (!visible) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform,
                screen, null, out Vector2 point);
            marker.rectTransform.anchoredPosition = point;
            float distance = Vector3.Distance(player.position, target.position);
            marker.text = "◆ " + distance.ToString("N0") + " m — " + destinationName;
        }
    }
}
