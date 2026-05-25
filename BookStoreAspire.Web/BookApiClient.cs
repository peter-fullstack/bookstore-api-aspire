namespace BookStoreAspire.Web
{
    public class BookApiClient(HttpClient httpClient)
    {
        public async Task<Book[]> GetBooksAsync(int maxItems = 10, CancellationToken cancellationToken = default)
        {
            List<Book>? books = null;

            await foreach (var book in httpClient.GetFromJsonAsAsyncEnumerable<Book>("/books", cancellationToken))
            {
                if (books?.Count >= maxItems)
                {
                    break;
                }

                if (book is not null)
                {
                    books ??= new List<Book>();
                    books.Add(book);
                }
            }

            return books?.ToArray() ?? Array.Empty<Book>();
        }
    }

    public record Book(Guid Id, string Title, string Author, decimal Price);
}
