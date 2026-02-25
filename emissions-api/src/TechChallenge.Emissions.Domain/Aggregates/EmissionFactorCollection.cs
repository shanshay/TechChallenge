using TechChallenge.Emissions.Domain.Entities;
using TechChallenge.Emissions.Domain.ValueObjects;

namespace TechChallenge.Emissions.Domain.Aggregates
{
    public class EmissionFactorCollection
    {
        private readonly List<Emission> _emissions = new();

        public UnixTimestamp From { get; }
        public UnixTimestamp To { get; }
        public IReadOnlyList<Emission> Emissions => _emissions.AsReadOnly();

        public EmissionFactorCollection(long from, long to)
        {
            From = new UnixTimestamp(from);
            To = new UnixTimestamp(to);
        }

        public void AddEmission(Emission emission)
        {
            if (emission.Timestamp < From.Value || emission.Timestamp > To.Value)
                throw new InvalidOperationException("Emission outside timeframe");

            _emissions.Add(emission);
        }
    }
}
