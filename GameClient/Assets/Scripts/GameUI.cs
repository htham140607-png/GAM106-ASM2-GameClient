using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class GameUI : MonoBehaviour
{
    [SerializeField] private ApiClient api;
    [SerializeField] private GameObject panelLogin;
    [SerializeField] private GameObject panelGame;
    [SerializeField] private TMP_InputField inputUsername;
    [SerializeField] private TMP_InputField inputPassword;
    [SerializeField] private Button buttonLogin;
    [SerializeField] private TMP_Text textLoginStatus;
    [SerializeField] private TMP_Text textWelcome;
    [SerializeField] private TMP_InputField inputCharacterName;
    [SerializeField] private TMP_Dropdown dropdownClass;
    [SerializeField] private Button buttonCreate;
    [SerializeField] private TMP_Dropdown dropdownCharacters;
    [SerializeField] private TMP_Text textStats;
    [SerializeField] private Button buttonLevelUp;
    [SerializeField] private TMP_Text textGameStatus;
    [SerializeField] private Button buttonLogout;

    private readonly List<ClassDto> classes = new();
    private readonly List<CharacterDto> characters = new();
    private bool pending;

    private void Start()
    {
        ShowLogin();
        buttonLogin.onClick.AddListener(() => StartCoroutine(Login()));
        buttonCreate.onClick.AddListener(() => StartCoroutine(CreateCharacter()));
        buttonLevelUp.onClick.AddListener(() => StartCoroutine(LevelUp()));
        buttonLogout.onClick.AddListener(() => ShowLogin());
        dropdownCharacters.onValueChanged.AddListener(_ => RefreshStats());
    }

    private IEnumerator Login()
    {
        var username = inputUsername.text.Trim();
        var password = inputPassword.text;
        if (username.Length == 0 || password.Length == 0)
        {
            textLoginStatus.text = "Hãy nhập tên đăng nhập và mật khẩu.";
            yield break;
        }

        buttonLogin.interactable = false;
        textLoginStatus.text = "Đang đăng nhập…";

        var body = JsonUtility.ToJson(new LoginRequest { username = username, password = password });
        ApiClient.Reply reply = default;
        yield return api.Send("POST", "/api/auth/login", body, result => reply = result);
        buttonLogin.interactable = true;

        if (!reply.Success)
        {
            textLoginStatus.text = reply.Status == 401 ? "Sai tên đăng nhập hoặc mật khẩu" : reply.Error;
            yield break;
        }

        var login = JsonUtility.FromJson<LoginResponse>(reply.Text);
        api.Token = login.token;
        inputPassword.text = "";
        panelLogin.SetActive(false);
        panelGame.SetActive(true);
        textWelcome.text = $"Xin chào {login.username}";
        textGameStatus.text = "Đang tải dữ liệu…";
        SetPending(true);

        yield return api.Send("GET", "/api/accounts/me", null, result => reply = result);
        if (HandleFailure(reply)) { SetPending(false); yield break; }

        var account = JsonUtility.FromJson<AccountDto>(reply.Text);
        textWelcome.text = $"Xin chào {account.username} · Số dư: {account.balance:N0} Xu";

        yield return api.Send("GET", "/api/classes", null, result => reply = result);
        if (HandleFailure(reply)) { SetPending(false); yield break; }

        classes.AddRange(JsonUtility.FromJson<ClassList>(Wrap(reply.Text)).items);
        dropdownClass.ClearOptions();
        dropdownClass.AddOptions(classes.ConvertAll(item => item.name));

        yield return ReloadCharacters();
        SetPending(false);
    }

    private IEnumerator ReloadCharacters()
    {
        ApiClient.Reply reply = default;
        yield return api.Send("GET", "/api/characters", null, result => reply = result);
        if (HandleFailure(reply)) yield break;

        characters.Clear();
        characters.AddRange(JsonUtility.FromJson<CharacterList>(Wrap(reply.Text)).items);
        textGameStatus.text = "";
        RefreshCharacters(0);
    }

    private IEnumerator CreateCharacter()
    {
        var name = inputCharacterName.text.Trim();
        if (name.Length < 2 || name.Length > 50)
        {
            textGameStatus.text = "Tên nhân vật phải có từ 2 đến 50 ký tự.";
            yield break;
        }
        if (classes.Count == 0) yield break;

        SetPending(true);
        textGameStatus.text = "Đang tạo nhân vật…";

        var body = JsonUtility.ToJson(new CreateCharacterRequest
        {
            name = name,
            classId = classes[dropdownClass.value].id
        });
        ApiClient.Reply reply = default;
        yield return api.Send("POST", "/api/characters", body, result => reply = result);

        if (!HandleFailure(reply))
        {
            var character = JsonUtility.FromJson<CharacterDto>(reply.Text);
            characters.Add(character);
            RefreshCharacters(characters.Count - 1);
            inputCharacterName.text = "";
            textGameStatus.text = $"Đã tạo {character.name} ({character.className})";
        }
        SetPending(false);
    }

    private IEnumerator LevelUp()
    {
        var index = dropdownCharacters.value;
        if (characters.Count == 0 || characters[index].level >= 100) yield break;

        SetPending(true);
        textGameStatus.text = "Đang thăng cấp…";

        var id = characters[index].id;
        ApiClient.Reply reply = default;
        yield return api.Send("POST", $"/api/characters/{id}/level-up", "{}", result => reply = result);

        if (reply.Success)
        {
            var character = JsonUtility.FromJson<CharacterDto>(reply.Text);
            characters[index] = character;
            RefreshCharacters(index);
            textGameStatus.text = character.level == 100 ? "Nhân vật đã đạt cấp tối đa (100)" : $"Lên cấp {character.level} thành công";
        }
        else if (reply.Status == 404)
        {
            yield return ReloadCharacters();
            if (panelGame.activeSelf && string.IsNullOrEmpty(textGameStatus.text))
                textGameStatus.text = reply.Error;
        }
        else
        {
            HandleFailure(reply);
        }
        SetPending(false);
    }

    private bool HandleFailure(ApiClient.Reply reply)
    {
        if (reply.Success) return false;
        if (reply.Status == 401)
            ShowLogin("Phiên đăng nhập hết hạn, hãy đăng nhập lại.");
        else
            textGameStatus.text = reply.Error;
        return true;
    }

    private void ShowLogin(string message = "")
    {
        api.Token = null;
        classes.Clear();
        characters.Clear();
        dropdownClass.ClearOptions();
        dropdownCharacters.ClearOptions();
        inputPassword.text = "";
        inputCharacterName.text = "";
        panelGame.SetActive(false);
        panelLogin.SetActive(true);
        textLoginStatus.text = message;
        SetPending(false);
    }

    private void RefreshCharacters(int index)
    {
        dropdownCharacters.ClearOptions();
        dropdownCharacters.AddOptions(characters.ConvertAll(item => $"{item.name} – {item.className} (Lv {item.level})"));
        dropdownCharacters.SetValueWithoutNotify(index);
        dropdownCharacters.RefreshShownValue();
        RefreshStats();
    }

    private void RefreshStats()
    {
        if (characters.Count == 0)
        {
            textStats.text = "Chưa có nhân vật – hãy tạo ở khung bên trái.";
            buttonLevelUp.interactable = false;
            return;
        }

        var current = characters[dropdownCharacters.value];
        textStats.text = $"Cấp: {current.level}\nHP: {current.hp}\nCông: {current.attack}\nThủ: {current.defense}";
        buttonLevelUp.interactable = !pending && current.level < 100;
    }

    private void SetPending(bool value)
    {
        pending = value;
        buttonCreate.interactable = !value && classes.Count > 0;
        buttonLogout.interactable = !value;
        dropdownClass.interactable = !value && classes.Count > 0;
        dropdownCharacters.interactable = !value && characters.Count > 0;
        RefreshStats();
    }

    private static string Wrap(string array) => "{\"items\":" + array + "}";
}

