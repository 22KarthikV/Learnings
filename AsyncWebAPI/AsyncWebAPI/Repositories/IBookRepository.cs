using AsyncWebAPI.Models;
namespace AsyncWebAPI.Repositories
{
    public interface IBookRepository
    {
        //Interfaces cannot have methods marked as Async, But we can give the type as Task
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book> GetBookByIdAsync(int id);
        Task<Book> AddBooksAsync(Book book);
        Task<Book> UpdateBooksAsync(Book book);
        Task<bool> DeleteBooksAsync(int id);
    }
}
