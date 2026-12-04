using UnityEngine;

// 클릭할 때마다 맞은 자리에 파티클 이펙트 프리팹을 만들어 재생하는 연출 컴포넌트.
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [SerializeField] private GameObject _effectPrefab;

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 프리팹이 비어 있으면 아무것도 하지 않는다.
        if (_effectPrefab == null)
        {
            return;
        }

        // 맞은 자리(프리팹의 원래 z 유지)에 이펙트를 만든다. 파티클이 끝나면 스스로 파괴된다.
        Vector3 position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, _effectPrefab.transform.position.z);
        Instantiate(_effectPrefab, position, Quaternion.identity);
    }
}
