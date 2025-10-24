using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniProjectA_MobileApp.Models;
using MiniProjectA_MobileApp.Views;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static System.Reflection.Metadata.BlobBuilder;

namespace MiniProjectA_MobileApp.ViewModels
{
  public partial class ViewBooksViewModel : ObservableObject
    {
        [ObservableProperty]
        public string? searchText;

        [ObservableProperty]
        public ObservableCollection<BookDto> _books; // { get; set; } = new();

        [ObservableProperty]
        public ObservableCollection<BookDto> _filteredBooks;// { get; set; } = new();
                                                            //  public ICommand ShowDetailsCommand { get; }


        public ViewBooksViewModel()
        {
            Books = new ObservableCollection<BookDto>();
            FilteredBooks = new ObservableCollection<BookDto>(Books);
        }

        partial void OnSearchTextChanged(string? value)
        {
            
        
            if (string.IsNullOrWhiteSpace(value))
            {
                var all = getBooks();
                Books = new ObservableCollection<BookDto>(Books);
            }
            else
            {
              

                var s = Books.Where(a =>
                (a.Title?.Contains(value, StringComparison.OrdinalIgnoreCase) ?? false) ||
                 (a.ISBN?.Contains(value, StringComparison.OrdinalIgnoreCase) ?? false) ||
                  (a.Genre?.Contains(value, StringComparison.OrdinalIgnoreCase) ?? false) ||
                   (a.Genre?.Contains(value, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();

                Books = new ObservableCollection<BookDto>(s);
            }
        }

   


        public async Task getBooks()
        {
            string url = "http://10.0.2.2:5015/api/Book";
            using (HttpClient client = new HttpClient())
            {
                
                    var thebooks = await client.GetFromJsonAsync<List<BookDto>>(url);
                if (thebooks != null)
                {
                    Books.Clear();
                    foreach (var book in thebooks)
                    {
                        Books.Add(new BookDto
                        {
                            BookId = book.BookId,
                            Title = book.Title,
                            Genre = book.Genre,
                            ISBN = book.ISBN,
                            Author = book.Author,
                            PublicationDate = book.PublicationDate,
                            Edition = book.Edition,
                            Publisher = book.Publisher,
                            Description = book.Description

                                    
        
    });

                    }

                }



             
            }
        }

       


    }
}
