namespace Scarline
{
    /// <summary>Bloquea input del coche hasta que el jugador pulse Jugar (WebGL / Horizon).</summary>
    public static class ScarlineDrivingGate
    {
        public static bool IsEngaged { get; private set; }
        public static bool DrivingAllowed { get; private set; } = true;

        public static void Engage() => IsEngaged = true;

        public static void AllowDriving(bool allowed = true) => DrivingAllowed = allowed;

        public static void Reset()
        {
            Engage();
            DrivingAllowed = false;
        }
    }
}