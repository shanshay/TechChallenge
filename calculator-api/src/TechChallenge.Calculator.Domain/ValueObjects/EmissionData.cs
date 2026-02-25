namespace TechChallenge.Calculator.Domain.ValueObjects
{
    public class EmissionData
    {
        public UnixTimestamp Timestamp { get; }
        public KgPerWattHour KgPerWattHour { get; }

        public EmissionData(long timestamp, double kgPerWattHour)
        {
            Timestamp = new UnixTimestamp(timestamp);
            KgPerWattHour = new KgPerWattHour(kgPerWattHour);
        }
    }
}
