using System.Collections;
using System.Collections.Generic;
using Severex.Tools;
using UnityEngine;

[CreateAssetMenu(menuName = "Severex/EmbeddedPaths", fileName = "ScriptablePaths")]
public class EmbeddedPath : ScriptableObject
{
    [SerializeField] private List<string> _embeddedPath;


    private void SetPaths(List<string> paths)
    {
        _embeddedPath ??= new List<string>();
        _embeddedPath.Clear();
        foreach (var k in paths)
        {
            var res = k.Replace(Application.streamingAssetsPath + "/", "");
            _embeddedPath.Add(res);
        }
    }

    public void Clear()
    {
        _embeddedPath ??= new List<string>();
        _embeddedPath.Clear();
    }

    public void AddPaths(List<string> paths)
    {
        _embeddedPath ??= new List<string>();
        foreach (var k in paths)
        {
            var res = k.Replace(Application.streamingAssetsPath + "/", "");
            _embeddedPath.Add(res);
        }
    }

    [ContextMenu("Edit")]
    public void Edit()
    {
        if (_embeddedPath == null) return;
        var newList = new List<string>();
        foreach (var k in _embeddedPath)
        {
            var res = k.Replace(Application.streamingAssetsPath + "/", "");
            newList.Add(res);
        }

        SetPaths(newList);
    }


    public bool IsFileExist(string path)
    {
        var res = path.Replace(Application.streamingAssetsPath + "/", "");
        var flag = _embeddedPath.Contains(res);

        return flag;
    }
}