using System;
using System.Collections.Generic;
using System.Text;

namespace WEB_353503_BAHMAT.Domain.Entities
{
    public class Electronics
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public double Price { get; set; }
        public string? ImagePath { get; set; }
        public string? ImageMimeType { get; set; }
    }
}
