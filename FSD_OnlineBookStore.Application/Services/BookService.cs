using FSD_OnlineBookStore.Application.DTOs;
using FSD_OnlineBookStore.Application.Interfaces;
using FSD_OnlineBookStore.Domain.Entities;


namespace FSD_OnlineBookStore.Application.Services
{
    public class BookService :IBookService
    {
        private readonly IBookRespository _repository;

        public BookService(IBookRespository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<BookDto>> GetAllAsync()
        {
            var books = await _repository.GetAllAsync();
            return books.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Price = b.Price,
                Category = b.Category
            });
        }

        public async Task<BookDto?> GetByIdAsync(int id)
        {
            var book = await _repository.GetByIdAsync(id);
            if (book == null) return null;

            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Price = book.Price,
                Category = book.Category
            };
        }

        public async Task<BookDto> AddAsync(BookDto dto)
        {
            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                Price = dto.Price,
                Category = dto.Category
            };

            var addedBook = await _repository.AddAsync(book);

            return new BookDto
            {
                Id = addedBook.Id,
                Title = addedBook.Title,
                Author = addedBook.Author,
                Price = addedBook.Price,
                Category = addedBook.Category
            };
        }

        public async Task<BookDto?> UpdateAsync(BookDto dto)
        {
            var book = new Book
            {
                Id = dto.Id,
                Title = dto.Title,
                Author = dto.Author,
                Price = dto.Price,
                Category = dto.Category
            };

            var updatedBook = await _repository.UpdateAsync(book);
            if (updatedBook == null) return null;

            return new BookDto
            {
                Id = updatedBook.Id,
                Title = updatedBook.Title,
                Author = updatedBook.Author,
                Price = updatedBook.Price,
                Category = updatedBook.Category
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

    }
}
