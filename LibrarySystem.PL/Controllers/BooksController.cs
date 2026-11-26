using AutoMapper;
using LibrarySystem.PL.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibrarySystem.PL.Controllers
{
    public class BooksController : Controller
    {
        private const int PageSize = 10;
        private const string ImagesFolder = "Images";
        private readonly IBookService _bookService;
        private readonly IAuthorService _authorService;
        private readonly IMapper _mapper;

        public BooksController(IBookService bookService, IAuthorService authorService, IMapper mapper)
        {
            _bookService = bookService;
            _authorService = authorService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchValue, int pageIndex = 1)
        {
            var result = await _bookService.GetAllAsync(searchValue, pageIndex, PageSize);

            if (!result.Succeeded || result.Data is null)
                return Problem(result.Error);

            var books = _mapper.Map<IEnumerable<BookViewModel>>(result.Data);
            var model = PaginatedList<BookViewModel>.Create(books, result.Data.TotalCount, result.Data.PageIndex, PageSize);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadAuthorsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookViewModel bookVM)
        {
            if (bookVM.CoverImage is not null && !DocumentSettings.IsValidImage(bookVM.CoverImage))
                ModelState.AddModelError(nameof(bookVM.CoverImage), "Only jpg, png or webp images up to 2 MB.");

            if (!ModelState.IsValid)
            {
                await LoadAuthorsAsync();
                return View(bookVM);
            }

            if (bookVM.CoverImage is not null)
                bookVM.CoverImageName = DocumentSettings.UploadFile(bookVM.CoverImage, ImagesFolder);

            var book = _mapper.Map<BookViewModel, Book>(bookVM);

            var result = await _bookService.CreateAsync(book);
            if (!result.Succeeded)
            {
                // remove the image we just saved because the book was not added
                if (bookVM.CoverImageName is not null)
                    DocumentSettings.DeleteFile(bookVM.CoverImageName, ImagesFolder);

                ModelState.AddModelError(string.Empty, result.Error!);
                await LoadAuthorsAsync();
                return View(bookVM);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
            => await BookControllerHandlerAsync(id, nameof(Details));

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
            => await BookControllerHandlerAsync(id, nameof(Edit));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, BookViewModel bookVM)
        {
            if (id != bookVM.Id)
                return BadRequest();

            if (bookVM.CoverImage is not null && !DocumentSettings.IsValidImage(bookVM.CoverImage))
                ModelState.AddModelError(nameof(bookVM.CoverImage), "Only jpg, png or webp images up to 2 MB.");

            if (ModelState.IsValid)
            {
                var oldImageName = bookVM.CoverImageName;

                if (bookVM.CoverImage is not null)
                    bookVM.CoverImageName = DocumentSettings.UploadFile(bookVM.CoverImage, ImagesFolder);

                var book = _mapper.Map<BookViewModel, Book>(bookVM);
                var result = await _bookService.UpdateAsync(book);

                if (result.Succeeded)
                {
                    // new image saved => remove the old one from wwwroot
                    if (bookVM.CoverImage is not null && oldImageName is not null)
                        DocumentSettings.DeleteFile(oldImageName, ImagesFolder);

                    return RedirectToAction(nameof(Index));
                }

                if (bookVM.CoverImage is not null && bookVM.CoverImageName is not null)
                    DocumentSettings.DeleteFile(bookVM.CoverImageName, ImagesFolder);
                bookVM.CoverImageName = oldImageName;

                ModelState.AddModelError(string.Empty, result.Error!);
            }

            await LoadAuthorsAsync();
            return View(bookVM);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
            => await BookControllerHandlerAsync(id, nameof(Delete));

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _bookService.DeleteAsync(id.Value);

            if (!result.Succeeded || result.Data is null)
                return NotFound();

            var book = result.Data;

            try
            {
                if (book.CoverImageName is not null)
                    DocumentSettings.DeleteFile(book.CoverImageName, ImagesFolder);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // the book is deleted but the image file couldn't be removed
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            return View(_mapper.Map<BookViewModel>(book));
        }

        private async Task<IActionResult> BookControllerHandlerAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _bookService.GetByIdAsync(id.Value);

            if (!result.Succeeded || result.Data is null)
                return NotFound();

            if (viewName == nameof(Edit))
                await LoadAuthorsAsync();

            var bookVM = _mapper.Map<BookViewModel>(result.Data);

            return View(viewName, bookVM);
        }

        // authors drop down list
        private async Task LoadAuthorsAsync()
        {
            var authors = (await _authorService.GetAllAsync(1, int.MaxValue)).Data
                          ?? PaginatedList<Author>.Create(Enumerable.Empty<Author>(), 1, 1);

            ViewBag.Authors = new SelectList(authors, "Id", "Name");
        }
    }
}
