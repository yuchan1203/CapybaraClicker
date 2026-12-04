using UnityEngine;

// 클릭할 때마다 맞은 자리에 대미지 플로터를 만들어 띄우는 연출 컴포넌트.
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [SerializeField] private DamageFloater _floaterPrefab;

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 프리팹이 비어 있으면 아무것도 하지 않는다.
        if (_floaterPrefab == null)
        {
            return;
        }

        // 플로터를 만들고 대미지와 맞은 위치를 넘겨 재생한다.
        DamageFloater floater = Instantiate(_floaterPrefab);
        floater.Play(clickInfo.Damage, clickInfo.HitPosition);
    }
}
