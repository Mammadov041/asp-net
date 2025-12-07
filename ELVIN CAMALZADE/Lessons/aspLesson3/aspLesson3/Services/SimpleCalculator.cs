namespace aspLesson3.Services
{
    public class SimpleCalculator : ICalculator
    {
        // public properties : 
        public decimal Data { get; set; } = default;

        // parametric constructor : 
        public SimpleCalculator()
        {
            Data = 100;
        }

        // methods : 
        public decimal Calculate(decimal amount)
        {
            Data += 100;
            return Data;
        }
    }
}
