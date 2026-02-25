using TechChallenge.Calculator.Domain.Entities;
using TechChallenge.Calculator.Domain.ValueObjects;

namespace TechChallenge.Calculator.Domain.Aggregates
{
    public class EmissionCalculation
    {
        private readonly List<MeasurementData> _measurements = new();
        private readonly List<EmissionData> _emissionFactors = new();
        private readonly Dictionary<UnixTimestamp, List<MeasurementData>> _measurementsByInterval = new();

        public UserId UserId { get; }
        public UnixTimestamp From { get; }
        public UnixTimestamp To { get; }

        public EmissionCalculation(string userId, long from, long to)
        {
            UserId = new UserId(userId);
            UserId.EnsureValid();
            From = new UnixTimestamp(from);
            To = new UnixTimestamp(to);

            if (From >= To)
                throw new ArgumentException("From must be less than To");
        }

        public void AddMeasurement(MeasurementData measurement)
        {
            if (measurement.Timestamp < From || measurement.Timestamp > To)
                throw new InvalidOperationException("Measurement outside timeframe");

            _measurements.Add(measurement);
            var interval = measurement.Timestamp.RoundToNearest15Minutes();

            if (!_measurementsByInterval.ContainsKey(interval))
                _measurementsByInterval[interval] = new List<MeasurementData>();

            _measurementsByInterval[interval].Add(measurement);
        }

        public void AddEmissionFactor(EmissionData factor)
        {
            if (factor.Timestamp < From || factor.Timestamp > To)
                throw new InvalidOperationException("Emission factor outside timeframe");

            _emissionFactors.Add(factor);
        }

        public Co2Kg CalculateTotalEmissions()
        {
            if (!_measurements.Any())
                return Co2Kg.Zero;

            var sortedFactors = _emissionFactors.OrderBy(f => f.Timestamp).ToList();
            var total = Co2Kg.Zero;

            foreach (var interval in _measurementsByInterval.Keys.OrderBy(k => k))
            {
                var factor = sortedFactors.LastOrDefault(f => f.Timestamp <= interval);
                if (factor == null) continue;

                var avgWatts = _measurementsByInterval[interval].Average(m => m.Watts.Value);
                var watts = new Watts(avgWatts);
                var kwh = watts.ToKilowattHourFor15Minutes();
                var co2 = kwh.MultiplyBy(factor.KgPerWattHour);

                total += co2;
            }

            return total;
        }
    }
}
