using AutoMapper;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;

namespace InIT_backend_02.HackArena.Configuration
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<Event, EventsWithDetails>();
            CreateMap<User, MemberWithDetails>();
            CreateMap<Event, EventsModel>();
        }
    }
}
