using UnityEngine;
using UnityEngine.InputSystem;

public class Clicker : MonoBehaviour
{
    private void Update()
    {
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame)
        {
            return;
        }
        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            ClickInfo clickInfo = new ClickInfo(GameManager.Instance.ClickPower, worldPosition, ClickType.Manual);
            capybara.Hit(clickInfo);
        }
    }
}