using System;
using System.Collections.Generic;
using System.Text;

namespace ProductManagementSystem.Application.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string ProductName {  get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedOn {  get; set; }
    }
}
