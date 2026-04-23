using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Lab7.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public string Greeting { get; } = "Welcome to Avalonia!";

        [ObservableProperty]
        private string inputSequence = string.Empty;

        public ObservableCollection<SequenceCount> Results { get; } = new();

        [RelayCommand]
        private void Count()
        {
            Results.Clear();

            if (string.IsNullOrWhiteSpace(InputSequence) || InputSequence.Length < 4)
            {
                return;
            }

            var seq = InputSequence.ToUpperInvariant();
            var counts = new Dictionary<string, int>();

            for (int i = 0; i + 4 <= seq.Length; i++)
            {
                var window = seq.Substring(i, 4);

                // accept only valid nucleotide windows composed of A, C, G, T
                if (window.All(c => c == 'A' || c == 'C' || c == 'G' || c == 'T'))
                {
                    counts[window] = counts.TryGetValue(window, out var v) ? v + 1 : 1;
                }
            }

            // order by count desc then by sequence for deterministic display
            foreach (var kv in counts.OrderByDescending(k => k.Value).ThenBy(k => k.Key))
            {
                Results.Add(new SequenceCount(kv.Key, kv.Value));
            }
        }
    }

    // public, top-level record so XAML can resolve vm:SequenceCount
    public record SequenceCount(string Sequence, int Count);
}
