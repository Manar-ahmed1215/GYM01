using AutoMapper;
using GYM01.Entities;
using GYM01.ViewModels.Members;

namespace GYM01.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
        }
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>().ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

        }
    }
}
