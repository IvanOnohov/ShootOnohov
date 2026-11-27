using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShootOnohov.Model
{
    public class OrderDetail
    {
        public int Id { get; set; }
        public int ServiceId { get; set; } 
        public int TovarId { get; set; }   
        public int Quantity { get; set; }  
    }
}