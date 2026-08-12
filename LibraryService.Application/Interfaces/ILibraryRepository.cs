using LibraryService.Domain.Entities;

namespace LibraryService.Application.Interfaces;

public interface ILibraryRepository
{
    Task<IEnumerable<Library>> GetAsync(int[] ids);

    Task<Library> AddAsync(Library library);

    Task<IEnumerable<Library>> AddRangeAsync(IEnumerable<Library> libraries);

    Task<Library> UpdateAsync(Library library);

    Task<bool> DeleteAsync(Library library);

    Task<bool> ExistsAsync(int id);
}