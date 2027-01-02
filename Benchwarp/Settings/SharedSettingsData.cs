using Benchwarp.Deploy;
using Benchwarp.Hotkeys;

namespace Benchwarp.Settings;

public class SharedSettingsData
{
    internal static SharedSettingsData CreateDefault()
    {
        return new()
        {
            HotkeyOverrides = new()
            {
                [HotkeyActions.LastBench] = HotkeyActions.LastBench,
                [HotkeyActions.StartBench] = HotkeyActions.StartBench,
                [HotkeyActions.DoorWarp] = HotkeyActions.DoorWarp,
                [HotkeyActions.DoorWarpPrefix] = HotkeyActions.DoorWarpPrefix,
                [HotkeyActions.NextPage] = HotkeyActions.NextPage,
                [HotkeyActions.WarpDeploy] = HotkeyActions.WarpDeploy,
                [HotkeyActions.DeployBench] = HotkeyActions.DeployBench,
            }
        };
    }

    public DeployStyles DeployStyle = DeployStyles.Bone;
    public Dictionary<string, string> HotkeyOverrides = [];
}
