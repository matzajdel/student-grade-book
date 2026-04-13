using AutoMapper;

namespace WebApplication1.Data.dto
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Subject, SubjectDto>();
            CreateMap<Class, ClassForLecturerDto>();
        }
    }
}
