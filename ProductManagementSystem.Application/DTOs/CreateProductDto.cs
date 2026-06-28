using System;
using System.Collections.Generic;
using System.Text;

namespace ProductManagementSystem.Application.DTOs
{
    public class CreateProductDto
    {
        public String ProductName {  get; set; } = string.Empty;
        public String CreatedBy { get; set; } = string.Empty;
    }
}
