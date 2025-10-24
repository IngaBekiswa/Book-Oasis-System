using Microsoft.EntityFrameworkCore;
using MiniProjectA_WebAPI.Models;

namespace MiniProjectA_WebAPI.Data
{
    public class DataContext: DbContext 
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) //base pushes recieved data(info) into the DbContext...
        {

        }

       // public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }
        public DbSet<BookCopy> BookCopies { get; set; }
        public DbSet<Fine> Fines { get; set; }
        public DbSet<Librarian> Librarians { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //This is for manipulating join tables...

            modelBuilder.Entity<BookAuthor>()
                .HasKey(a => new { a.AuthorId, a.BookId });

            //modelBuilder.Entity<BookAuthor>()
            //    .HasOne(a => a.Author)
            //    .WithMany(b => b.BookAuthors)
            //    .HasForeignKey(c => c.AuthorId);

            modelBuilder.Entity<BookAuthor>()
                .HasOne(a => a.Book)
                .WithMany(b => b.BookAuthors)
                .HasForeignKey(c => c.BookId);



            modelBuilder.Entity<Book>()   //Ensuring that when a book is deleted, related copies are also deleted
                   .HasMany(a => a.BookCopies)
                   .WithOne(b => b.Book)
                   .HasForeignKey(c => c.BookId)
                   .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Loan>()               //Added
                .HasOne(l => l.Reservation)
                .WithMany()
                .HasForeignKey(c => c.ReservationId)
                .OnDelete(DeleteBehavior.NoAction);
 

            //  modelBuilder.Entity<Loan>()               //Added now now
            //.HasOne(l => l.BookCopy)
            //.WithMany(b=> b.Loans)
            //.HasForeignKey(c => c.BookCopyId)
            //.OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<Reservation>()
                .HasOne(a => a.Member)
                .WithMany(b => b.Reservations)
                .HasForeignKey(c => c.MemberId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Reservation>()  //Added
      .HasOne(r => r.BookCopy)  //added
      .WithMany(c => c.Reservations)
      .HasForeignKey(r => r.BookCopyId)
      .OnDelete(DeleteBehavior.Restrict); // prevents cascade delete

            modelBuilder.Entity<Loan>() //Added
              .HasOne(a => a.Member)
              .WithMany(b => b.Loan)
              .HasForeignKey(c => c.MemberId)
              .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Fine>() //Added for the fine?
           .HasOne(a => a.Member)
           .WithMany(b => b.Fines)
           .HasForeignKey(c => c.MemberId)
           .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Fine>()
        .Property(f => f.Amount)
        .HasPrecision(18, 2); // 18 total digits, 2 after decimal point
        }


    }
}
