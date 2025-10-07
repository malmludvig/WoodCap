using AutoMapper;
using WoodCap.Entities.Books;
using WoodCap.Services.Dtos.Books;

namespace WoodCap.ObjectMapping;

public class WoodCapAutoMapperProfile : Profile
{
    public WoodCapAutoMapperProfile()
    {
        CreateMap<Book, BookDto>();
        CreateMap<CreateUpdateBookDto, Book>();
        CreateMap<BookDto, CreateUpdateBookDto>();
        /* Create your AutoMapper object mappings here */
    }
}
