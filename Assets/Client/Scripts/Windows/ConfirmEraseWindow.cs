using System.Collections;
using System.IO;
using Severex.Analytics;
using Severex.Tools.Extensions;
using Severex.Windows;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmEraseWindow : BaseWindowAnimatedPosAlpha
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
        AnalyticsManager.SendResetProgress();
        StartCoroutine(ResetProcess());

    }
    
    private void OnClickCancelButton()
    {
        IsShadowWaitNewWindow = true;
        Close(() =>
        {
            _windowsManager.OpenWindow<SettingsWindow>().Initialize();
        });
    }

    private IEnumerator ResetProcess()
    {
        yield return null;
        yield return new WaitForSeconds(5F);//TRIV-1027 add delay

        //Place to send request to backend

        AnalyticsManager.FogetMe();
        yield return null;

        if (Directory.Exists(Application.persistentDataPath))
        {
            string[] filePaths = Directory.GetFiles(Application.persistentDataPath);
            foreach (string filePath in filePaths) File.Delete(filePath);

            string[] directoriesPaths = Directory.GetDirectories(Application.persistentDataPath);
            foreach (string dictionary in directoriesPaths) Directory.Delete(dictionary, true);
            //Directory.Delete(Application.persistentDataPath, true);
        }

        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        yield return null;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
			Application.Quit();
#endif
    }
}
