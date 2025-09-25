namespace DateNight.Models;

public class DateCalculator
{
    public string CoffeeCost { get; set; }
    public string DinnerCost { get; set; }
    public string MovieCost { get; set; }

    public string GetTotalCost()
    {
        double dblCoffee, dblDinner, dblMovie;

        if (!Double.TryParse(CoffeeCost, out dblCoffee))
        {
            if (!string.IsNullOrEmpty(CoffeeCost))
            {
                throw new Exception("Invalid Coffee Cost");
            }
        }
        
        if (!Double.TryParse(DinnerCost, out dblDinner))
        {
            if (!string.IsNullOrEmpty(DinnerCost))
            {
                throw new Exception("Invalid Dinner Cost");
            }
        }
        
        if (!Double.TryParse(MovieCost, out dblMovie))
        {
            if (!string.IsNullOrEmpty(MovieCost))
            {
                throw new Exception("Invalid Movie Cost");
            }
        }
        
        return (dblCoffee+dblDinner+dblMovie).ToString("C");
    }
}