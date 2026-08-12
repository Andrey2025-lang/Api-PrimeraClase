using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;

namespace LibraryService.Application.Services;

public class LibrariesService : ILibrariesService
{
    private readonly ILibraryRepository _libraryRepository;

    public LibrariesService(ILibraryRepository libraryRepository)
    {
        _libraryRepository = libraryRepository;
    }

    public async Task<IEnumerable<Library>> Get(int[] ids)
    {
        return await _libraryRepository.GetAsync(ids);
    }

    public async Task<Library> Add(Library library)
    {
        return await _libraryRepository.AddAsync(library);
    }

    public async Task<IEnumerable<Library>> AddRange(IEnumerable<Library> libraries)
    {
        return await _libraryRepository.AddRangeAsync(libraries);
    }

    public async Task<Library> Update(Library library)
    {
        return await _libraryRepository.UpdateAsync(library);
    }

    public async Task<bool> Delete(Library library)
    {
        return await _libraryRepository.DeleteAsync(library);
    }
}