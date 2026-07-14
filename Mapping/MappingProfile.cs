using AutoMapper;
using LibraryManagement.API.DTOs;
using LibraryManagement.API.Entities;

namespace LibraryManagement.API.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Book <-> BookDto (Author/Category isimlerini duz alan olarak tasiyoruz)
            CreateMap<Book, BookDto>()
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.Name))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

            CreateMap<CreateBookDto, Book>();
            CreateMap<UpdateBookDto, Book>();

            // Author <-> AuthorDto
            CreateMap<Author, AuthorDto>();
            CreateMap<CreateAuthorDto, Author>();
            CreateMap<UpdateAuthorDto, Author>();

            // Category <-> CategoryDto
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();
        }
    }
}
