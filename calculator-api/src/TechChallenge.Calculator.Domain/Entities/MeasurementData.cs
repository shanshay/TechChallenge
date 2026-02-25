using TechChallenge.Calculator.Domain.ValueObjects;

namespace TechChallenge.Calculator.Domain.Entities
{
    public class MeasurementData
    {
        public UnixTimestamp Timestamp { get; }
        public Watts Watts { get; }

        public MeasurementData(long timestamp, double watts)
        {
            Timestamp = new UnixTimestamp(timestamp);
            Watts = new Watts(watts);
        }
    }
}
