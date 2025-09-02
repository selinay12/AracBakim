using AracBakim.Entities.DTOs;
using AracBakim.Entities.Entity;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.Business.Mapper
{
    public class MapperProfile: Profile
    {
        public MapperProfile()
        {
            CreateMap<Vehicle, VehicleDto>().ReverseMap();
            CreateMap<MaintenanceTracking, MaintenanceDto>().ReverseMap();
        }
    }

}
