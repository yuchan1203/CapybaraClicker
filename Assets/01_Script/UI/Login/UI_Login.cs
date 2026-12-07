using System.Collections;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 이메일 로그인과 회원가입 화면을 보여 주고, 입력 확인과 로딩 연출 뒤 게임 씬으로 넘기는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";
    private const int MinPasswordLength = 6;
    private const float LoadingDuration = 1.5f;

    private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    private static readonly Color MatchColor = new Color(0.3f, 0.75f, 0.3f);
    private static readonly Color MismatchColor = new Color(1f, 0.294f, 0.294f);

    [Header("헤더")]
    [SerializeField] private TextMeshProUGUI _titleText;

    [Header("입력 패널")]
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private GameObject _confirmGroup;
    [SerializeField] private TMP_InputField _confirmInput;
    [SerializeField] private GameObject _matchMessage;
    [SerializeField] private TextMeshProUGUI _matchMessageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private TextMeshProUGUI _loginButtonLabel;
    [SerializeField] private Button _modeLink;
    [SerializeField] private TextMeshProUGUI _modeLinkText;

    [Header("로딩 패널")]
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    // 지금 회원가입 모드인지 나타낸다.
    private bool _isSignUp;

    private void Start()
    {
        // 버튼과 입력 이벤트를 연결한다.
        _loginButton.onClick.AddListener(OnClickSubmit);
        _modeLink.onClick.AddListener(OnClickModeLink);
        _passwordInput.onValueChanged.AddListener(OnPasswordChanged);
        _confirmInput.onValueChanged.AddListener(OnPasswordChanged);

        // 로딩 패널은 숨기고 입력 패널을 보여 준다.
        _loadingPanel.SetActive(false);
        _loginPanel.SetActive(true);

        // 로그인 모드로 시작한다.
        SetMode(false);
    }

    private void OnDestroy()
    {
        // 버튼과 입력 이벤트 연결을 해제한다.
        _loginButton.onClick.RemoveListener(OnClickSubmit);
        _modeLink.onClick.RemoveListener(OnClickModeLink);
        _passwordInput.onValueChanged.RemoveListener(OnPasswordChanged);
        _confirmInput.onValueChanged.RemoveListener(OnPasswordChanged);
    }

    private void SetMode(bool isSignUp)
    {
        // 모드를 저장한다.
        _isSignUp = isSignUp;

        // 모드에 맞게 제목과 버튼, 전환 링크 글자를 바꾼다.
        string modeName = isSignUp ? "회원가입" : "로그인";
        _titleText.text = modeName;
        _loginButtonLabel.text = modeName;
        _modeLinkText.text = isSignUp
            ? "이미 계정이 있으신가요? <color=#FFAE00><u>로그인</u></color>"
            : "계정이 없으신가요? <color=#FFAE00><u>회원가입</u></color>";

        // 회원가입일 때만 비밀번호 확인 칸을 보여 준다.
        _confirmGroup.SetActive(isSignUp);

        // 이전 모드의 안내 문구와 확인 입력을 지운다.
        _messageText.text = string.Empty;
        _confirmInput.text = string.Empty;
        RefreshMatchMessage();
    }

    private void OnClickModeLink()
    {
        // 로그인과 회원가입 모드를 서로 바꾼다.
        SetMode(!_isSignUp);
    }

    private void OnPasswordChanged(string value)
    {
        // 비밀번호가 바뀔 때마다 일치 여부 문구를 갱신한다.
        RefreshMatchMessage();
    }

    private void RefreshMatchMessage()
    {
        // 회원가입 모드가 아니거나 확인 칸이 비어 있으면 문구를 숨긴다.
        bool isVisible = _isSignUp && _confirmInput.text.Length > 0;
        _matchMessage.SetActive(isVisible);
        if (!isVisible)
        {
            return;
        }

        // 두 비밀번호가 같은지에 따라 문구와 색을 정한다.
        bool isMatch = _passwordInput.text == _confirmInput.text;
        _matchMessageText.text = isMatch ? "비밀번호가 일치합니다" : "비밀번호가 일치하지 않습니다";
        _matchMessageText.color = isMatch ? MatchColor : MismatchColor;
    }

    private void OnClickSubmit()
    {
        // 입력을 확인해서 문제가 있으면 안내 문구를 띄우고 끝낸다.
        string error = Validate();
        if (error != null)
        {
            _messageText.text = error;
            return;
        }

        // 문제가 없으면 안내 문구를 지우고 로딩을 시작한다.
        _messageText.text = string.Empty;
        StartCoroutine(LoadingRoutine());
    }

    // 입력이 올바르면 null, 아니면 보여 줄 안내 문구를 돌려준다.
    private string Validate()
    {
        // 이메일이 비었는지, 형식이 맞는지 확인한다.
        string email = _emailInput.text.Trim();
        if (email.Length == 0)
        {
            return "이메일을 입력해 주세요.";
        }

        if (!EmailPattern.IsMatch(email))
        {
            return "이메일 형식이 올바르지 않습니다.";
        }

        // 비밀번호가 비었는지 확인한다.
        string password = _passwordInput.text;
        if (password.Length == 0)
        {
            return "비밀번호를 입력해 주세요.";
        }

        // 로그인 모드는 여기까지만 확인한다.
        if (!_isSignUp)
        {
            return null;
        }

        // 회원가입은 비밀번호 길이와 확인 칸 일치까지 확인한다.
        if (password.Length < MinPasswordLength)
        {
            return $"비밀번호는 {MinPasswordLength}자 이상이어야 합니다.";
        }

        if (password != _confirmInput.text)
        {
            return "비밀번호가 일치하지 않습니다.";
        }

        return null;
    }

    private IEnumerator LoadingRoutine()
    {
        // 입력 패널을 숨기고 로딩 패널을 보여 준다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);

        // 정해진 시간 동안 진행도를 0에서 1까지 올린다.
        float elapsed = 0f;
        while (elapsed < LoadingDuration)
        {
            elapsed += Time.deltaTime;
            SetProgress(Mathf.Clamp01(elapsed / LoadingDuration));
            yield return null;
        }

        // 진행도를 100%로 맞추고 게임 씬으로 넘어간다.
        SetProgress(1f);
        SceneManager.LoadScene(GameSceneName);
    }

    private void SetProgress(float progress)
    {
        // 슬라이더와 퍼센트 글자를 같은 값으로 맞춘다.
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";
    }
}
