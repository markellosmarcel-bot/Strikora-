using System;
using UnityEngine;
namespace Strikora.Gameplay
{
    /// <summary>Connect UI buttons or a dropdown to Select10, Select15, Select30.</summary>
    public sealed class MatchDurationSelector : MonoBehaviour
    {
        public int SelectedMinutes => MatchDurationSettings.SelectedMinutes;
        public event Action<int> OnSelectionChanged;
        public bool Select10() => Select(10);
        public bool Select15() => Select(15);
        public bool Select30() => Select(30);
        public bool Select(int minutes)
        {
            if (!MatchDurationSettings.Select(minutes)) return false;
            OnSelectionChanged?.Invoke(minutes);
            return true;
        }
        public bool IsSelected(int minutes) => SelectedMinutes == minutes;
    }
}