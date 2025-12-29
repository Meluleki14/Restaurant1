namespace Restaurant1.Models
{
    public class ApplicationUser
    {
        public ICollection<Order>? Orders { get ; set; }
    }
}
