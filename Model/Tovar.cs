using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShootOnohov.Model
{
    public class Tovar
    {
        public int Id { get; set; }                    
        public string Article { get; set; }             
        public string Name { get; set; }                
        public string Unit { get; set; }                
        public decimal Price { get; set; }              
        public string Supplier { get; set; }            
        public string Manufacturer { get; set; }        
        public string Category { get; set; }            
        public int Discount { get; set; }               
        public int StockQuantity { get; set; }         
        public string Description { get; set; }        
        public string Photo { get; set; }

        public string PhotoPath
        {
            get
            {               
                if (string.IsNullOrWhiteSpace(Photo))
                    return null;

                return $"/Image/{Photo}";
            }
        }
    }
}