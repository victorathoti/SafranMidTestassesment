namespace TechAssessment.Domain.Models
{
    using System;
    using System.Collections.Generic;
    using System.Text;


    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public List<Order> Orders { get; set; } = new();
    }

}
