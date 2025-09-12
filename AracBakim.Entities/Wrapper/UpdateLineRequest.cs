using AracBakim.Entities.DTOs;
using AracBakim.Entities.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.Entities.Wrapper
{
    public sealed class UpdateLineRequest
    {
        public LineUpdateDto Line { get; set; }
        public AppUser User { get; set; }

    }
}
