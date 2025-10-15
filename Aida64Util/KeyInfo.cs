namespace Aida64Util
{
    public record KeyInfo(byte Xor, int Edition, int B, int C, int D, int LicenseCount, DateOnly Date, int ValidInDays, int InvalidAfterDays)
    {
        public static KeyInfo CreateRandom(Random random)
            => new(
                Xor: (byte)random.Next(byte.MaxValue),
                Edition: 2,
                B: random.Next(100, 990),
                C: 10,
                D: 1,
                LicenseCount: 1,
                Date: DateOnly.FromDateTime(DateTime.Today),
                ValidInDays: 0,
                InvalidAfterDays: 3650
            );

        public bool IsValid =>
            Edition == 2 &&
            B != 999 && B >= 100 && B < 990 &&
            C <= 0x64u &&
            D <= 0x64u &&
            LicenseCount != 0xFFFF && LicenseCount != 0 && LicenseCount < 798 &&
            ValidInDays < 3653 &&
            InvalidAfterDays < 3653 && InvalidAfterDays != 0 &&
            Date.Year >= 2004 && Date.Year <= 2099 && Date.Month != 0 && Date.Month <= 12;

        public override string ToString()
        {
            return string.Join("\n", typeof(KeyInfo).GetProperties().Select(p => $"{p.Name}: {p.GetValue(this)}"));
        }
    }

}
