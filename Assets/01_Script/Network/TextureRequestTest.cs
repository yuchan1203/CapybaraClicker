using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 목표: TextRequest를 사용하여 서버에서 텍스트 데이터를 요청하고 로컬에 저장하는 테스트 스크립트입니다.
public class TextureRequestTest : MonoBehaviour
{
    // 0. URL을 설정합니다.
    [SerializeField] private string _url; // 특정 데이터가 있는 주소
    [SerializeField] private RawImage _rawImage;

    private void Start()
    {
        StartCoroutine(GetTexture());
    }

    private IEnumerator GetTexture()
    {
        // HTTP 웹 서버는 요청을 보내면 응답을 주는 약속을 가지고 있다.

        // 1. 주소로 보낼 요청 객체를 만든다.
        UnityWebRequest request = UnityWebRequest.Get(_url);

        // 2. 요청을 보낸다.
        yield return request.SendWebRequest();

        // 4. 응답의 데이터를 확인한다.
        Debug.Log(request.downloadHandler.text);
        _rawImage.texture = DownloadHandlerTexture.GetContent(request);
        _rawImage.SetNativeSize();
    }
}