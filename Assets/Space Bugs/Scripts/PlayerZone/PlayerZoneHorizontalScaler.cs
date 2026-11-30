using UnityEngine;

namespace SpaceBugs
{
    public class PlayerZoneHorizontalScaler : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private bool _isUp;

        private void Start()
        {
            SetPosition();
        }

        private void SetPosition()
        {
            Vector2 safeAreaPos = _isUp ? Screen.safeArea.max : Screen.safeArea.min;
            float positionY =_camera.ScreenToWorldPoint(safeAreaPos).y;
            transform.position = new Vector2(transform.position.x, positionY);
        }
    }
}
