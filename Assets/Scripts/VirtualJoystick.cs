using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [Header("Assign in Inspector")]
    public RectTransform joystickBg;
    public RectTransform joystickHandle;

    [Header("Tuning")]
    public float handleRange = 60f; // 손잡이 최대 이동 반경(픽셀)

    private Vector2 inputVector = Vector2.zero;

    public Vector2 Direction => inputVector; // (-1~1, -1~1)

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (joystickBg == null || joystickHandle == null) return;

        Vector2 pos;
        // 화면 터치를 조이스틱 BG의 로컬 좌표로 변환
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickBg,
            eventData.position,
            eventData.pressEventCamera,
            out pos
        );

        // BG 중심 기준으로 정규화
        Vector2 radius = joystickBg.sizeDelta * 0.5f;
        Vector2 normalized = new Vector2(pos.x / radius.x, pos.y / radius.y);

        // 길이 1로 제한
        inputVector = Vector2.ClampMagnitude(normalized, 1f);

        // 핸들 이동
        joystickHandle.anchoredPosition = inputVector * handleRange;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        inputVector = Vector2.zero;
        if (joystickHandle != null)
            joystickHandle.anchoredPosition = Vector2.zero;
    }
}