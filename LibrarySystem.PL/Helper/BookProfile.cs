using AutoMapper;

namespace LibrarySystem.PL.Helper
{
    public class BookProfile : Profile
    {
        public BookProfile()
        {
            CreateMap<Book, BookViewModel>();

            // the Author object is not coming from the form, only AuthorId
            CreateMap<BookViewModel, Book>()
                .ForMember(dest => dest.Author, opt => opt.Ignore());
        }
    }
}
