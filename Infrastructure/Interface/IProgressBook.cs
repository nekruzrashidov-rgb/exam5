using Domain.Models;
using Infrastructure.Dtos.ProgresBookDto;

namespace Infrastructure.Interface;

public interface IProgressBook
{
    Task<List<GetProgresBookDto>> GetProgressBook();
    Task<bool> AddProgressBook(ProgressBook progressBook);
    Task<bool> UpdateProgressBook(ProgressBook progressBook);
    Task<bool> DeleteProgressBook(int id);

}
