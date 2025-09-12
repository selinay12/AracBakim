using AracBakim.Entities.DTOs;
using AracBakim.Entities.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.Entities.Wrapper
{
    public sealed class UpdateVehicleRequest
    {
        public VehicleDto Vehicle { get; set; }
        public AppUser User { get; set; }

    }
}
