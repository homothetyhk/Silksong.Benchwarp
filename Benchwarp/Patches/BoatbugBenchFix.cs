using Benchwarp.Benches;
using Benchwarp.Data;
using Benchwarp.Events;
using Benchwarp.Settings;
using PrepatcherPlugin;

namespace Benchwarp.Patches;

public static class BoatbugBenchFix
{
    public static bool Enabled { get; private set; }
    public static bool ForceEnabled => forceEnableRequests.Nonempty;
    public static bool ForceDisabled => forceDisableRequests.Nonempty;
    private static bool BaseShouldEnable => BenchwarpPlugin.ConfigSettings.IncludeBoatbugBenches;

    private static readonly RequestManager forceEnableRequests = new(UpdateState, UpdateState);
    private static readonly RequestManager forceDisableRequests = new(UpdateState, UpdateState);

    private static readonly HashSet<string> boatBugLocations =
    [
        SceneNames.Bay_01,
        SceneNames.Bay_Island_Twins,
        SceneNames.Bay_Island_Clam,
        SceneNames.Bay_Island_Tavern,
        SceneNames.Bay_Raft, // not a sub travel location!
        SceneNames.Bay_Island_Test,
        SceneNames.Bay_Fort_01,
        SceneNames.Bay_Mansion,
        SceneNames.Bay_Island
    ];

    /// <summary>
    /// Force disables the Boatbug bench injector and patch. If multiple callers call <see cref="ForceDisable"/>, then all must dispose to revert to base behavior.
    /// Errors if currently force enabled.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static IDisposable ForceDisable()
    {
        if (ForceEnabled) throw new InvalidOperationException($"BoatbugBenchFix is already force enabled!");
        return forceDisableRequests.CreateHandle();
    }

    /// <summary>
    /// Force enables the Boatbug bench injector and patch. If multiple callers call <see cref="ForceEnable"/>, then all must dispose to revert to base behavior.
    /// Errors if currently force disabled.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static IDisposable ForceEnable()
    {
        if (ForceDisabled) throw new InvalidOperationException($"BoatbugBenchFix is already force disabled!");
        return forceEnableRequests.CreateHandle();
    }

    internal static void UpdateState()
    {
        if (ForceEnabled)
        {
            if (!Enabled) Enable();
        }
        else
        {
            if (Enabled && !BaseShouldEnable) Disable();
        }
        if (ForceDisabled)
        {
            if (Enabled) Disable();
        }
        else
        {
            if (!Enabled && BaseShouldEnable) Enable();
        }
    }

    private static void Enable()
    {
        PlayerDataVariableEvents.OnGetBool += OnGetBool;
        BenchListModifiers.BenchInjectors.Add(GetBoatbugBenches);
        Enabled = true;
    }

    private static void Disable()
    {
        PlayerDataVariableEvents.OnGetBool -= OnGetBool;
        BenchListModifiers.BenchInjectors.Remove(GetBoatbugBenches);
        Enabled = false;
    }

    internal static void Hook()
    {
        ConfigSettings.OnIncludeBoatbugBenchesChanged += UpdateState;
        UpdateState();
    }

    internal static void Unhook()
    {
        ConfigSettings.OnIncludeBoatbugBenchesChanged -= UpdateState;
        Disable();
    }

    private static bool OnGetBool(PlayerData pd, string fieldName, bool current)
    {
        if (fieldName == nameof(PlayerData.UnlockedBaySubmersible)
            && PlayerDataAccess.respawnMarkerName == RespawnMarkerNames.RestBench_Boat
            && boatBugLocations.Contains(PlayerDataAccess.respawnScene)
            && PlayerDataAccess.respawnScene != SceneNames.Bay_01
            && GameManager.instance.entryGateName != "bot_sub")
        {
            return false;
        }
        return current;
    }

    private static IEnumerable<BenchData> GetBoatbugBenches()
    {
        return
        [
            BaseBenchList.TwinIslesBoat,
            BaseBenchList.ClambiteCoveBoat,
            BaseBenchList.SharpshoalReefBoat,
            BaseBenchList.SaltyShellBoat,
            BaseBenchList.ScourersFortBoat,
            BaseBenchList.SaltbreakManorBoat,
            BaseBenchList.ReelersRaftBoat,
            BaseBenchList.GamorgaBoat,
        ];
    }


    private class RequestManager(Action onNonempty, Action onEmpty)
    {
        private readonly HashSet<Handle> handles = [];
        public bool Nonempty => handles.Count > 0;

        public IDisposable CreateHandle()
        {
            Handle result = new(this);
            handles.Add(result);
            if (handles.Count == 1) onNonempty();
            return result;
        }

        private void DisposeHandle(Handle handle)
        {
            if (handles.Remove(handle) && handles.Count == 0) onEmpty();
        }

        private class Handle(RequestManager parent) : IDisposable
        {
            public void Dispose()
            {
                parent.DisposeHandle(this);
            }
        }
    }
}
