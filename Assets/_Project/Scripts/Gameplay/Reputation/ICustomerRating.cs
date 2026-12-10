namespace ChaiWala.Gameplay.Reputation
{
    /// <summary>Stars one customer gives the stall.</summary>
    public interface ICustomerRating
    {
        /// <param name="patienceFraction">For a served customer: patience left (0..1) when the order was taken. Ignored otherwise.</param>
        float Rate(CustomerOutcome outcome, float patienceFraction);
    }
}
