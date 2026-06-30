using Severex.Windows;
using UnityEngine;
using UnityEngine.UI;

public class EraseDataWindow : BaseWindowAnimatedPosAlpha
{
    [SerializeField] private Button _cancelButton;
    [SerializeField] private Button _deleteButton;
    
    
    private void Start()
    {
        _deleteButton.onClick.AddListener(OnClickDeleteButton);
        _cancelButton.onClick.AddListener(OnClickCancelButton);
    }
    

    private void OnClickDeleteButton()
    {
        IsShadowWaitNewWindow = true;
        Close(() =>
        {
            _windowsManager.OpenWindow<ConfirmEraseWindow>();
        });
    }
    
    private void OnClickCancelButton()
    {
        IsShadowWaitNewWindow = true;
        Close(() =>
        {
            _windowsManager.OpenWindow<AboutWindow>();
        });
    }
}
