using System.Diagnostics;

namespace PhantomBladeZeroTrainer.Trainer;

internal static class Memory
{
    internal static bool Find() => Process.GetProcessesByName("phantom").Length > 0;
}
