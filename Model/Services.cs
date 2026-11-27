using System;

namespace ShootOnohov.Model
{
    public class Service
    {
        public int Id { get; set; }
        public int OrderNumber { get; set; }      
        public DateTime OrderDate { get; set; }   
        public DateTime DeliveryDate { get; set; }
        public int PickupPointId { get; set; }   
        public int UserId { get; set; }          
        public int PickupCode { get; set; }       
        public string Status { get; set; }        
    }
}