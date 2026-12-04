using DG.Tweening;
using TMPro;
using UnityEngine;

// 대미지 숫자를 띄워 위로 올리며 흐리게 만든 뒤 스스로 사라지는 플로터 컴포넌트.
public class DamageFloater : MonoBehaviour
{
    [Header("떠오름")]
    [SerializeField] private float _riseDistance = 1f;
    [SerializeField] private float _duration = 0.6f;

    private TMP_Text _text;

    private void Awake()
    {
        // 자식에 있는 숫자 텍스트를 찾아 둔다.
        _text = GetComponentInChildren<TMP_Text>();
    }

    public void Play(double damage, Vector2 position)
    {
        // 맞은 자리에서 시작하고 "+대미지" 문자열을 넣는다.
        transform.position = position;
        _text.text = "+" + damage.ToFormattedString();

        // 위로 올라가는 움직임과 흐려지는 연출을 함께 재생한다.
        Sequence sequence = DOTween.Sequence();
        sequence.Join(transform.DOMoveY(position.y + _riseDistance, _duration).SetEase(Ease.OutCubic));
        sequence.Join(_text.DOFade(0f, _duration).SetEase(Ease.InQuad));

        // 끝나면 오브젝트를 없애고, 오브젝트가 먼저 사라지면 Tween도 함께 끊는다.
        sequence.OnComplete(() => Destroy(gameObject));
        sequence.SetLink(gameObject);
    }
}
