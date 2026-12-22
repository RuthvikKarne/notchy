namespace Notchify.Core;

/// <summary>Save and restore the visible feature set and Home card layout for named workflows.</summary>
public static class WorkspaceProfiles
{
    public static WorkspacePreset Save(string name)
    {
        name = string.IsNullOrWhiteSpace(name) ? "Workspace" : name.Trim();
        var current = SettingsStore.Current;
        var preset = new WorkspacePreset
        {
            Name = name,
            EnabledModules = current.Modules.Where(x => x.Enabled).Select(x => x.Id).ToList(),
            HomeCards = current.Behavior.HomeCards.Select(Clone).ToList(),
        };
        var existing = current.Workspaces.FindIndex(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (existing >= 0) current.Workspaces[existing] = preset;
        else current.Workspaces.Add(preset);
        SettingsStore.NotifyChanged();
        return preset;
    }

    public static bool Apply(WorkspacePreset preset)
    {
        var current = SettingsStore.Current;
        var known = preset.EnabledModules.ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in current.Modules.ToList())
            if (Notch.Modules.Get(entry.Id) is { } module && Notch.Modules.IsEnabled(module) != known.Contains(entry.Id))
                Notch.Modules.SetEnabled(entry.Id, known.Contains(entry.Id));
        if (preset.HomeCards.Count > 0)
            current.Behavior.HomeCards = preset.HomeCards.Select(Clone).ToList();
        SettingsStore.NotifyChanged();
        return true;
    }

    public static void Delete(WorkspacePreset preset)
    {
        SettingsStore.Current.Workspaces.Remove(preset);
        SettingsStore.NotifyChanged();
    }

    private static HomeCard Clone(HomeCard card) => new() { Type = card.Type, Cols = card.Cols, Rows = card.Rows };
}
