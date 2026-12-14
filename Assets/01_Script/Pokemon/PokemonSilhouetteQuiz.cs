using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// PokeAPI에서 무작위 포켓몬을 받아 실루엣으로 보여 주고 이름을 맞히게 하는 퀴즈 컨트롤러.
public class PokemonSilhouetteQuiz : MonoBehaviour
{
    private const string SpeciesApiUrl = "https://pokeapi.co/api/v2/pokemon-species/";
    private const string ArtworkUrl = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/";
    private const int MinPokemonId = 1;
    private const int MaxPokemonId = 1025;
    private const int RequestTimeoutSeconds = 10;

    [Header("문제 표시")]
    [SerializeField] private RawImage _pokemonImage;
    [SerializeField] private TextMeshProUGUI _questionText;
    [SerializeField] private TextMeshProUGUI _resultText;

    [Header("입력")]
    [SerializeField] private TMP_InputField _answerInput;
    [SerializeField] private Button _submitButton;
    [SerializeField] private Button _nextButton;

    // 현재 문제의 정답 이름(한국어·영어)과 진행 상태.
    private string _koreanName = string.Empty;
    private string _englishName = string.Empty;
    private bool _isReady;
    private bool _isRevealed;
    private Texture2D _currentTexture;
    private Coroutine _quizRoutine;

    private void Start()
    {
        // 버튼과 입력창 이벤트를 연결한다.
        _submitButton.onClick.AddListener(OnClickSubmit);
        _nextButton.onClick.AddListener(OnClickNext);
        _answerInput.onSubmit.AddListener(OnSubmitInput);

        // 첫 문제를 불러온다.
        LoadNextQuestion();
    }

    private void OnDestroy()
    {
        // 이벤트 연결을 해제한다.
        _submitButton.onClick.RemoveListener(OnClickSubmit);
        _nextButton.onClick.RemoveListener(OnClickNext);
        _answerInput.onSubmit.RemoveListener(OnSubmitInput);

        // 내려받은 텍스처를 정리한다.
        ReleaseTexture();
    }

    // 다음 문제 버튼을 누르면 새 문제를 불러온다.
    private void OnClickNext()
    {
        // 새 문제를 시작한다.
        LoadNextQuestion();
    }

    // 입력창에서 엔터를 누르면 정답을 확인한다.
    private void OnSubmitInput(string text)
    {
        // 확인 버튼과 같은 처리를 한다.
        OnClickSubmit();
    }

    // 확인 버튼을 누르면 입력한 이름을 검사한다.
    private void OnClickSubmit()
    {
        // 문제가 준비되지 않았거나 이미 공개됐으면 무시한다.
        if (!_isReady || _isRevealed)
        {
            return;
        }

        // 입력이 비어 있으면 안내한다.
        string answer = Normalize(_answerInput.text);
        if (answer.Length == 0)
        {
            _resultText.text = "이름을 입력해 주세요.";
            return;
        }

        // 한국어 또는 영어 이름과 같으면 정답 처리한다.
        if (answer == Normalize(_koreanName) || answer == Normalize(_englishName))
        {
            RevealAnswer();
            return;
        }

        // 틀리면 다시 입력할 수 있게 한다.
        _resultText.text = "틀렸어요! 다시 도전해 보세요.";
        _answerInput.text = string.Empty;
        _answerInput.ActivateInputField();
    }

    // 진행 중인 요청을 멈추고 새 문제를 시작한다.
    private void LoadNextQuestion()
    {
        // 이전 요청이 남아 있으면 중단한다.
        if (_quizRoutine != null)
        {
            StopCoroutine(_quizRoutine);
        }

        // 새 문제 요청을 시작한다.
        _quizRoutine = StartCoroutine(LoadQuestionRoutine());
    }

    // 포켓몬 이름과 일러스트를 받아 실루엣 문제를 준비한다.
    private IEnumerator LoadQuestionRoutine()
    {
        // 문제 상태와 화면을 초기화한다.
        _isReady = false;
        _isRevealed = false;
        _koreanName = string.Empty;
        _englishName = string.Empty;
        _answerInput.text = string.Empty;
        _answerInput.interactable = false;
        _submitButton.interactable = false;
        _nextButton.interactable = false;
        _questionText.text = "이 포켓몬은 누구일까요?";
        _resultText.text = "포켓몬을 불러오는 중...";
        ShowTexture(null, true);

        // 무작위 도감 번호를 고른다.
        int pokemonId = UnityEngine.Random.Range(MinPokemonId, MaxPokemonId + 1);

        // 종 정보를 요청해 한국어·영어 이름을 얻는다.
        using (UnityWebRequest request = UnityWebRequest.Get(SpeciesApiUrl + pokemonId))
        {
            request.timeout = RequestTimeoutSeconds;
            yield return request.SendWebRequest();

            // 요청이 실패하면 안내하고 다음 문제 버튼만 켠다.
            if (request.result != UnityWebRequest.Result.Success)
            {
                ShowLoadError("포켓몬 정보를 불러오지 못했습니다.");
                yield break;
            }

            // 응답에서 이름을 꺼낸다.
            SpeciesResponse species = JsonUtility.FromJson<SpeciesResponse>(request.downloadHandler.text);
            _englishName = FindName(species, "en");
            _koreanName = FindName(species, "ko");
            if (string.IsNullOrEmpty(_englishName))
            {
                _englishName = species != null ? species.name : string.Empty;
            }
        }

        // 이름을 하나도 얻지 못하면 안내한다.
        if (string.IsNullOrEmpty(_englishName) && string.IsNullOrEmpty(_koreanName))
        {
            ShowLoadError("포켓몬 데이터를 읽지 못했습니다.");
            yield break;
        }

        // 공식 일러스트를 요청한다.
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(ArtworkUrl + pokemonId + ".png"))
        {
            request.timeout = RequestTimeoutSeconds;
            yield return request.SendWebRequest();

            // 요청이 실패하면 안내한다.
            if (request.result != UnityWebRequest.Result.Success)
            {
                ShowLoadError("포켓몬 이미지를 불러오지 못했습니다.");
                yield break;
            }

            // 받은 이미지를 실루엣으로 보여 준다.
            ShowTexture(DownloadHandlerTexture.GetContent(request), true);
        }

        // 입력을 받을 수 있게 한다.
        _isReady = true;
        _resultText.text = "이름을 입력하고 확인을 눌러 주세요.\n(한국어·영어 모두 정답)";
        _answerInput.interactable = true;
        _submitButton.interactable = true;
        _nextButton.interactable = true;
        _answerInput.ActivateInputField();
        _quizRoutine = null;
    }

    // 불러오기 실패를 안내하고 다음 문제로 넘어갈 수 있게 한다.
    private void ShowLoadError(string message)
    {
        // 안내 문구를 보여 준다.
        _resultText.text = message + "\n다음 문제를 눌러 다시 시도해 주세요.";

        // 다음 문제 버튼만 켠다.
        _nextButton.interactable = true;
        _quizRoutine = null;
    }

    // 정답을 맞히면 원래 색으로 공개한다.
    private void RevealAnswer()
    {
        // 공개 상태로 바꾸고 입력을 막는다.
        _isRevealed = true;
        _answerInput.interactable = false;
        _submitButton.interactable = false;

        // 실루엣을 원래 색으로 되돌린다.
        _pokemonImage.color = Color.white;

        // 정답 이름을 보여 준다.
        _questionText.text = BuildDisplayName();
        _resultText.text = "정답!";
    }

    // 텍스처를 실루엣 또는 원래 색으로 표시한다.
    private void ShowTexture(Texture2D texture, bool isSilhouette)
    {
        // 이전 텍스처를 정리하고 새 텍스처로 바꾼다.
        if (texture != _currentTexture)
        {
            ReleaseTexture();
            _currentTexture = texture;
        }

        // 실루엣이면 검은색으로 칠한다.
        _pokemonImage.texture = texture;
        _pokemonImage.color = isSilhouette ? Color.black : Color.white;
        _pokemonImage.enabled = texture != null;
    }

    // 내려받은 텍스처를 메모리에서 해제한다.
    private void ReleaseTexture()
    {
        // 텍스처가 있으면 파괴한다.
        if (_currentTexture != null)
        {
            Destroy(_currentTexture);
            _currentTexture = null;
        }
    }

    // 화면에 보여 줄 정답 이름을 만든다.
    private string BuildDisplayName()
    {
        // 한국어 이름이 없으면 영어 이름만 보여 준다.
        if (string.IsNullOrEmpty(_koreanName))
        {
            return _englishName;
        }

        // 영어 이름이 없으면 한국어 이름만 보여 준다.
        if (string.IsNullOrEmpty(_englishName))
        {
            return _koreanName;
        }

        // 둘 다 있으면 함께 보여 준다.
        return $"{_koreanName} ({_englishName})";
    }

    // 종 정보에서 원하는 언어의 이름을 찾는다.
    private static string FindName(SpeciesResponse species, string language)
    {
        // 이름 목록이 없으면 빈 문자열을 돌려준다.
        if (species == null || species.names == null)
        {
            return string.Empty;
        }

        // 언어 코드가 같은 이름을 찾는다.
        foreach (LocalizedName entry in species.names)
        {
            if (entry.language != null && entry.language.name == language)
            {
                return entry.name;
            }
        }

        // 찾지 못하면 빈 문자열을 돌려준다.
        return string.Empty;
    }

    // 비교용으로 공백·하이픈·마침표를 빼고 소문자로 바꾼다.
    private static string Normalize(string text)
    {
        // 비어 있으면 빈 문자열을 돌려준다.
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        // 구분 기호를 지우고 소문자로 바꾼다.
        return text.Trim()
            .Replace(" ", string.Empty)
            .Replace("-", string.Empty)
            .Replace(".", string.Empty)
            .ToLowerInvariant();
    }

    // PokeAPI pokemon-species 응답 중 필요한 부분. 필드 이름은 JSON 키와 같아야 해서 소문자 public 필드로 둔다.
    [Serializable]
    private class SpeciesResponse
    {
        public string name;
        public LocalizedName[] names;
    }

    // 언어별 이름 한 개.
    [Serializable]
    private class LocalizedName
    {
        public string name;
        public NamedResource language;
    }

    // 이름만 가진 PokeAPI 리소스 참조.
    [Serializable]
    private class NamedResource
    {
        public string name;
    }
}
