using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.DTOs
{
    public class BasketItemDto
    {
        [Required(ErrorMessage = "Product Id is Required")]
        public int Id { get; set; }
        [Required(ErrorMessage = "Product Name is Required")]
        public string ProductName { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public double Price { get; set; }
        [Range(1, 50)]
        public int Quantity { get; set; }
    }
}
