namespace prjCostCalculator
{
    public interface ICurrencyStrategy
    {
        
        public Task<decimal> GetRateAsync();

    }
}