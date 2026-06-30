using Client;
using Client.Leaderboard;
using Severex.Analytics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

public class EnterNucknameField : MonoBehaviour
{
    [SerializeField] private TMP_InputField _inputField;
    [SerializeField] private TextMeshProUGUI _inputText;
    [SerializeField] private Button _openInputButton;
    [SerializeField] private NonDrawingGraphic _openInputButtonRaycast;
 

    [SerializeField] private Color _editColor;
    [SerializeField] private Color _normalColor;
    
    private const int NICKNAME_LEGTH = 18;
    private const string POSTFIX = " <sprite=0>";

    private void Start()
    {
        _openInputButton.onClick.AddListener(OpenInputForEdit);
        _inputField.onSubmit.AddListener((st)=>
        {
            ConfirmNickname();
        });
        _inputField.characterLimit = NICKNAME_LEGTH;
        _inputField.characterValidation = TMP_InputField.CharacterValidation.CustomValidator;
        _inputField.onValidateInput += (text, index, addedChar) => ValidateInput(text,addedChar);
    }

    public void Initialize()
    {
        _openInputButton.interactable = true;
        _openInputButtonRaycast.raycastTarget = true;
        _inputField.text = AppData.PlayerName + POSTFIX;
        _inputText.color = _normalColor;
    }

    public void Dispose()
    {
        _openInputButton.interactable = true;
        _openInputButtonRaycast.raycastTarget = true;
        _inputText.color = _normalColor;
    }

    private void OpenInputForEdit()
    {
        _inputField.Select();
        _inputField.ActivateInputField();
        _openInputButton.interactable = false;
        _openInputButtonRaycast.raycastTarget = false;

        _inputText.color = _editColor;
        var str = _inputText.text;
        str = str.Replace(POSTFIX, "");
        _inputField.text = str;
    }

    private void ConfirmNickname()
    {
        if (string.IsNullOrEmpty(_inputField.text))
        { 
            return;
        }
        
        _openInputButton.interactable = true;
        _openInputButtonRaycast.raycastTarget = true;
        _inputText.color = _normalColor;
        
        var newNickName = _inputField.text;
        _inputField.text = newNickName + POSTFIX;
    }

    public void SaveNickname()
    {
        if (string.IsNullOrEmpty(_inputField.text))
        { 
            return;
        }
        
        var str = _inputText.text;
        str = str.Replace(POSTFIX, "");

        AnalyticsManager.UsernameEdit(AppData.PlayerName, str);
        
        AppData.PlayerName = str;
        LeaderboardManager.Instance.RenamePlayer(str);
    }

    private char ValidateInput(string str,char ch)
    {
        if(str.Length == 0 && ch == ' ') return '\0';
        if (str.Length > 0)
        {
            if(str.ToCharArray()[str.Length-1] == ' ' && ch == ' ') return '\0';
        }

        return ch;
    }
    
}
