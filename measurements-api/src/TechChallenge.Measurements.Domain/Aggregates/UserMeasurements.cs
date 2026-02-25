using TechChallenge.Measurements.Domain.Entities;
using TechChallenge.Measurements.Domain.ValueObjects;

namespace TechChallenge.Measurements.Domain.Aggregates
{
    public class UserMeasurements
    {
        private readonly List<Measurement> _measurements = new();

        public UserId UserId { get; }
        public long From { get; private set; }
        public long To { get; private set; }
        public IReadOnlyList<Measurement> Measurements => _measurements.AsReadOnly();

        public UserMeasurements(string userId, long from, long to)
        {
            UserId = new UserId(userId);
            UserId.EnsureValid();
            From = from;
            To = to;
        }

        public void AddMeasurement(Measurement measurement)
        {
            if (measurement.UserId != UserId.Value)
                throw new InvalidOperationException($"Measurement belongs to user {measurement.UserId}");

            if (measurement.Timestamp < From || measurement.Timestamp > To)
                throw new InvalidOperationException("Measurement outside timeframe");

            _measurements.Add(measurement);
        }
    }
}
