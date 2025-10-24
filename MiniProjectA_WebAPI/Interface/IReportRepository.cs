using MiniProjectA_WebAPI.Dto;
using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Interface
{
    public interface IReportRepository
    {
        //Get Methods
        ICollection<Report> GetReports();
        ICollection<Report> GetReportsByLibrarians(int id);
        ICollection<Report> GetReportsByManagers(int ManagerId);
        ICollection<MostLoanedBooksDto> GetMostLoanedBooks();
        ICollection<MostPopularGenresDto> GetMostPopularGenres();
        Report GetReport(int id);


        bool ReportExists(int ReportId);

        //Create Methods

        bool CreateReport(Report report);
        bool Save();

        //Update Method
        bool UpdateReport(Report report);

        //Delete Method
        bool DeleteReport(Report report);
    }
}
