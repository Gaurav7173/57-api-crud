using System;
using System.Collections.Generic;

namespace WebApiCRUD.Models
{
    public partial class User
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Gender { get; set; }
        public long? Age { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}
