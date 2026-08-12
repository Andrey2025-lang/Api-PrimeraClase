using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;
using LibraryService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.Infrastructure.Persistence.Repositories;

public class LibraryRepository : ILibraryRepository
{
    private readonly LibraryContext _context;

    public LibraryRepository(LibraryContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Library>> GetAsync(int[] ids)
    {
        var query = _context.Libraries.AsQueryable();

        if (ids != null && ids.Any())
            query = query.Where(x => ids.Contains(x.Id));

        return await query.ToListAsync();
    }

    public async Task<Library> AddAsync(Library library)
    {
        await _context.Libraries.AddAsync(library);
        await _context.SaveChangesAsync();
        return library;
    }

    public async Task<IEnumerable<Library>> AddRangeAsync(IEnumerable<Library> libraries)
    {
        await _context.Libraries.AddRangeAsync(libraries);
        await _context.SaveChangesAsync();
        return libraries;
    }

    public async Task<Library> UpdateAsync(Library library)
    {
        var libraryForChanges = await _context.Libraries.SingleAsync(x => x.Id == library.Id);
        libraryForChanges.Name = library.Name;
        libraryForChanges.Location = library.Location;

        _context.Libraries.Update(libraryForChanges);
        await _context.SaveChangesAsync();
        return library;
    }

    public async Task<bool> DeleteAsync(Library library)
    {
        _context.Libraries.Remove(library);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Libraries.AnyAsync(x => x.Id == id);
    }
}