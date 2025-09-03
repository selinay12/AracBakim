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
            
            // MaintenanceTracking'den MaintenanceDto'ya mapping (sadece okuma için)
            CreateMap<MaintenanceTracking, MaintenanceDto>();
            
            // MaintenanceDto'dan MaintenanceTracking'e mapping - Vehicle navigation property'sini ignore et
            CreateMap<MaintenanceDto, MaintenanceTracking>()
                .ForMember(dest => dest.Vehicle, opt => opt.Ignore());
            
            // MaintenanceCreateDto'dan MaintenanceTracking'e mapping
            CreateMap<MaintenanceCreateDto, MaintenanceTracking>()
                .ForMember(dest => dest.Vehicle, opt => opt.Ignore());
        }
    }
}
