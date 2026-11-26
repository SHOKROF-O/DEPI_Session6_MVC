namespace LibrarySystem.BLL.Implementations
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        public BookRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        // search by title (or ISBN) and bring the author with it
        public async Task<IEnumerable<Book>> GetAllAsync(string title)
            => await _dbSet.Include(b => b.Author)
                           .AsNoTracking()
                           .Where(b => b.Title.ToLower().Contains(title.ToLower()) || b.ISBN.Contains(title))
                           .ToListAsync();

        public async Task<IEnumerable<Book>> GetAllWithAuthorAsync()
            => await _dbSet.Include(b => b.Author).AsNoTracking().ToListAsync();

        public async Task<bool> AnyForAuthorAsync(int authorId)
            => await _dbSet.AnyAsync(b => b.AuthorId == authorId);
    }
}
