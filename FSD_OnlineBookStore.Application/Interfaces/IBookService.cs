using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FSD_OnlineBookStore.Application.DTOs;


namespace FSD_OnlineBookStore.Application.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllAsync();
        Task<BookDto?> GetByIdAsync(int id);
        Task<BookDto> AddAsync(BookDto dto);
        Task<BookDto?> UpdateAsync(BookDto dto);
        Task<bool> DeleteAsync(int id);

    }
}
