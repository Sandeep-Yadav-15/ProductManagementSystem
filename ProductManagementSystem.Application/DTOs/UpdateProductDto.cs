using System;
using System.Collections.Generic;
using System.Text;

namespace ProductManagementSystem.Application.DTOs
{
    public class UpdateProductDto
    {
        public string ProductName { get; set; } = string.Empty;
        public string ModifiedBy { get; set; } = string.Empty;
    }
}
