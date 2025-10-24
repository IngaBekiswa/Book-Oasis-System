using AutoMapper;
using MiniProjectA_WebAPI.Dto;
using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Helper
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles() 
        {
            
            CreateMap<Book, BookDto>();
            CreateMap<Fine, FineDto>();
            CreateMap<Librarian, LibrarianDto>();
            CreateMap<Loan, LoanDto>();
            CreateMap<Member, MemberDto>();
            CreateMap<Report, ReportDto>();
            CreateMap<Reservation, ReservationDto>();
            CreateMap<BookCopy, BookCopyDto>();
            CreateMap<Member, MemberReadDto>();
            //Do the inverse as well...
           
            CreateMap<BookDto, Book>();
            CreateMap<FineDto, Fine>();
            CreateMap<LibrarianDto, Librarian>();
            CreateMap<LoanDto, Loan>();
            CreateMap<MemberDto, Member>();
            CreateMap<ReportDto, Report>();
            CreateMap<ReservationDto, Reservation>();
            CreateMap<BookCopyDto, BookCopy>();
            CreateMap<MemberReadDto, Member>();
        }

    
    }
}
