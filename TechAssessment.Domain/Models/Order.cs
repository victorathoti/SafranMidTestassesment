namespace TechAssessment.Domain.Models
{
    using System;
    using System.Collections.Generic;
    using System.Text;


    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public User User { get; set; }
    }

}
