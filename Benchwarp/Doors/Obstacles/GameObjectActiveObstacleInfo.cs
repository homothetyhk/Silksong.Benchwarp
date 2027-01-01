using UnityEngine;
using UnityEngine.SceneManagement;

namespace Benchwarp.Doors.Obstacles;

/// <summary>
/// An <see cref="ObstacleInfo"/> of which activating/deactivating a GameObject affects the obstacle.
/// </summary>
public record GameObjectActiveObstacleInfo(string ObjPath, bool Active, ObstacleType Type, ObstacleSeverity Severity, ObstacleSaveInfo? SaveInfo = null)
    : ObstacleInfo(ObjPath, Type, Severity, SaveInfo)
{
    public override void Open(Scene scene)
    {
        GameObject? obj = FindObj(scene);
        if (!Active) CleanupAdditiveSceneLoaders(obj);
        obj?.SetActive(Active);
    }
}
