using System;

namespace ShootOnohov.Model
{
    public class PickupPoint
    {
        public int Id { get; set; }
        public int Artichy { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public int? Queue { get; set; }
    }
}