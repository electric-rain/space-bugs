using UnityEngine;

namespace SpaceBugs
{
    public class PlayerZoneVerticalScaler : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        private const float FullSize = 2f;

        private void Start()
        {
            SetSize();
        }

        private void SetSize()
        {
            float yScale = _camera.ScreenToWorldPoint(Screen.safeArea.max).y * FullSize;
            BoxCollider2D boxCollider2D = GetComponent<BoxCollider2D>();
            boxCollider2D.size = new Vector2(boxCollider2D.size.x, yScale);
        }
    }
}
