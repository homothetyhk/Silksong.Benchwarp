using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Benchwarp.Util;

internal static class SceneExtensions
{
    private static readonly List<GameObject> rootObjects = new(500);

    private static GameObject? FindGameObjectInternal(string path, IReadOnlyList<GameObject> rootObjects)
    {
        string[] segments = path.Split('/');
        if (segments.Length == 0)
            return null;

        ParseSegment(segments[0], out string rootName, out int rootIndex);
        GameObject? root = FindNthRootByName(rootObjects, rootName, rootIndex);
        if (root == null)
            return null;

        Transform? current = root.transform;
        foreach (string segment in segments.Skip(1))
        {
            ParseSegment(segment, out string name, out int matchIndex);
            current = FindNthChildByName(current, name, matchIndex);
            if (current == null) break;
        }

        if (current != null)
            return current.gameObject;
        else
            return null;
    }

    /// <summary>
    /// Objects in the same hierarchy with the same name can be differentiated by an "[x]" suffix in the path segment.
    /// e.g. the first child with duplicate name corresponds to "objectName[0]" and the second that appears will be "objectName[1]".
    /// </summary>
    /// <param name="s"></param>
    /// <param name="path"></param>
    /// <param name="warnIfNotFound"></param>
    /// <returns></returns>
    public static GameObject? FindGameObject(this Scene s, string path, bool warnIfNotFound)
    {
        s.GetRootGameObjects(rootObjects);
        GameObject? result = null;

        try
        {
            result = FindGameObjectInternal(path, rootObjects);
            return result;
        }
        finally
        {
            if (result == null && warnIfNotFound)
                LogWarn($"Failed to find object {path} in scene {s.name}. Existing objects are {s.Dump()}.");

            rootObjects.Clear();
        }
    }

    private static readonly Regex segmentRegex = new("^([^/\\[\\]]+)\\[(\\d+)\\]$");

    private static void ParseSegment(string segment, out string name, out int matchIndex)
    {
        if (segmentRegex.Match(segment) is Match { Success: true } m)
        {
            name = m.Groups[1].Value;
            matchIndex = int.Parse(m.Groups[2].Value);
        }
        else
        {
            name = segment;
            matchIndex = 0;
        }
    }

    private static GameObject? FindNthRootByName(IReadOnlyList<GameObject> roots, string name, int matchIndex) =>
        roots.Where(g => g.name == name).Skip(matchIndex).FirstOrDefault();

    private static Transform? FindNthChildByName(Transform parent, string name, int matchIndex) =>
        parent.OfType<Transform>().Where(t => t.name == name).Skip(matchIndex).FirstOrDefault();

    private static string Dump(this Scene s) => string.Join("\n", s.Traverse().Select(p => p.path));

    private static List<(string path, GameObject go)> Traverse(this Scene s)
    {
        s.GetRootGameObjects(rootObjects);
        try
        {
            List<(string, GameObject)> results = new();
            foreach (GameObject g in rootObjects)
            {
                TraverseInternal(string.Empty, g.transform, results);
            }
            return results;
        }
        finally
        {
            rootObjects.Clear();
        }
    }

    private static void TraverseInternal(string path, Transform t, List<(string, GameObject)> results)
    {
        path = $"{path}/{t.name}";
        results.Add((path, t.gameObject));
        foreach (Transform u in t)
        {
            TraverseInternal(path, u, results);
        }
    }
}
