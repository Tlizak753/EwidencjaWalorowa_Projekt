using System;
using AutoMapper;
using Projekt_APP.DTOs;
using Projekt_APP.Models;

namespace Projekt_APP.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<NbpRateDto, Notowanie>()
                .ForMember(d => d.Data, opt => opt.MapFrom(s => DateTime.Parse(s.EffectiveDate)))
                .ForMember(d => d.Cena_Zamkniecia, opt => opt.MapFrom(s => s.Mid))
                .ForMember(d => d.Cena_Otwarcia, opt => opt.MapFrom(s => s.Mid))
                .ForMember(d => d.Cena_Max, opt => opt.MapFrom(s => s.Mid))
                .ForMember(d => d.Cena_Min, opt => opt.MapFrom(s => s.Mid));
        }
    }
}