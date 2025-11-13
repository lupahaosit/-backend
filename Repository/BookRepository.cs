using BookmasterServer.Models.Interfaces;
using Microsoft.EntityFrameworkCore;
using BookmasterServer.Models;
using Microsoft.EntityFrameworkCore.Internal;

namespace BookmasterServer.Repository
{
    public class BookRepository : DbContext, IBookRepository
    {
        private DbSet<Book> _books;
        //Переделать добавить список авторов в book
        private DbSet<BookAuthor> _bookAuthors;
        //Переделать аналогично авторам
        //Переделать bookSubject у разных книг может быть одина и таже тема.
        private DbSet<BookSubject> _bookSubjects;
        
        public BookRepository(DbContextOptions<BookRepository> options) : base(options)
        {
            
        }
        
        public async Task<List<Book>> GetBookByFilter(BookFilter bookFilter, int page, int pageSize)
        {
            IQueryable<Book> result = _books;
            
            if(!string.IsNullOrEmpty(bookFilter.title))
                result = result.Where(book => book.Title.Equals(bookFilter.title));
            
            //Так будет выглядеть после добавления списка Authors в Book
            //if(!string.IsNullOrEmpty(bookFilter.author))
            //    result = result.Where(book => book.Authors.Any(author => author.Name.Equals(bookFilter.author)))
            
            
            //Вот что будет если не делать List<Author> в классе Book
            //Необходимо выполнять каждый раз соединения на уровне кода.
            if (bookFilter.authors.Count != 0)
            {
                var booksWithAuthors = result.LeftJoin(_bookAuthors, book => book.Key, bookAuthor => bookAuthor.BookKey,
                    (book, author) => new Tuple<Book, Author>(book, author.Author));
                booksWithAuthors = booksWithAuthors.Where(bookAuthors => 
                            bookFilter.authors.Any(authorsName => authorsName.Equals(bookAuthors.Item2.Name)));
                
                result = booksWithAuthors.Select(bookAuthors => bookAuthors.Item1);
            }

            //Аналогично нужно будет сделать с subjects это ужас
            if (bookFilter.subjects.Count != 0)
            {
                var bookWithSubjects = result.LeftJoin(_bookSubjects, book => book.Key, subject => subject.BookKey,
                    (book, subject) => new Tuple<Book, string>(book, subject.Subject));
                
                bookWithSubjects = bookWithSubjects.Where(bookSubject => 
                    bookFilter.subjects.Any(subjectName => subjectName.Equals(bookSubject.Item2)));
                
                result = bookWithSubjects.Select(bookSubjects => bookSubjects.Item1);
            }
            
            //добавить пагинацию
            
            return result.ToList();
        }

        public async Task<int> GetCountBooks()
        {
            return  await _books.CountAsync();
        }
    }
}