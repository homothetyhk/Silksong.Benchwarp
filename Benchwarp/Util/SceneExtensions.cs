using UnityEngine;
using UnityEngine.SceneManagement;



namespace Benchwarp.Util
{
    internal static class SceneExtensions
    {
        private static readonly List<GameObject> rootObjects = new(500);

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
                string[] segments = path.Split('/');
                ParseSegment(segments[0], out string rootName, out int rootIndex);

                if (segments.Length == 1)
                {
                    result = FindNthRootByName(rootObjects, rootName, rootIndex);
                }
                else
                {
                    int seenRoots = 0;
                    for (int r = 0; r < rootObjects.Count; r++)
                    {
                        GameObject root = rootObjects[r];
                        if (root.name != rootName) continue;
                        if (seenRoots < rootIndex)
                        { 
                            seenRoots++;
                            continue;
                        }

                        Transform? current = root.transform;
                        for (int i = 1; i < segments.Length; i++)
                        {
                            ParseSegment(segments[i], out string name, out int matchIndex);
                            current = FindNthChildByName(current, name, matchIndex);
                            if (current == null) break;
                        }

                        if (current != null)
                        {
                            result = current.gameObject;
                            break;
                        }

                        seenRoots++;
                    }
                }
            }
            finally
            {
                if (result == null && warnIfNotFound)
                {
                    LogWarn($"Failed to find object {path} in scene {s.name}. Existing objects are {s.Dump()}.");
                }

                rootObjects.Clear();
            }

            return result;
        }

        private static void ParseSegment(string segment, out string name, out int matchIndex)
        {
            int openBracket = segment.LastIndexOf('[');
            if (openBracket < 0)
            {
                name = segment;
                matchIndex = 0;
                return;
            }

            name = segment.Substring(0, openBracket);
            string indexPart = segment.Substring(openBracket + 1, segment.Length - openBracket - 2);
            matchIndex = int.Parse(indexPart);
        }

        private static GameObject? FindNthRootByName(List<GameObject> roots, string name, int matchIndex)
        {
            int seen = 0;
            for (int i = 0; i < roots.Count; i++)
            {
                GameObject root = roots[i];
                if (root.name != name) continue;
                if (seen == matchIndex) return root;
                seen++;
            }
            return null;
        }

        private static Transform? FindNthChildByName(Transform parent, string name, int matchIndex)
        {
            int seen = 0;
            int childCount = parent.childCount;
            for (int i = 0; i < childCount; i++)
            {
                Transform child = parent.GetChild(i);
                if (child.name != name) continue;
                if (seen == matchIndex) return child;
                seen++;
            }
            return null;
        }

        private static string Dump(this Scene s) => string.Join("\n", s.Traverse().Select(p => p.path));

        private static List<(string path, GameObject go)> Traverse(this Scene s)
        {
            s.GetRootGameObjects(rootObjects);
            List<(string, GameObject)> results = new();
            foreach (GameObject g in rootObjects)
            {
                TraverseInternal(string.Empty, g.transform, results);
            }
            return results;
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
}
