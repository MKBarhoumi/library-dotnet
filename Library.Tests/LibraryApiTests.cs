using System;
using System.Collections.Generic;
using System.Text;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Library.Tests;
public class LibraryApiTests
{
    private static async Task<long> CreateBook( HttpClient client, string title = "Test Book", string author = "Test Author", string isbn = "9780375760396")
    {
        var response = await client.PostAsJsonAsync( "/api/books", new {
                title, author, isbn
            });

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        return json.GetProperty("id").GetInt64();
    }

    private static async Task<long> CreateMember(
        HttpClient client,
        string name = "Test Member",
        string email = "test@test.com")
    {
        var response = await client.PostAsJsonAsync( "/api/members", new {
                name, email });

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        return json.GetProperty("id").GetInt64();
    }

    private static async Task<long> BorrowBook( HttpClient client, long bookId, long memberId)
    {
        var response = await client.PostAsJsonAsync( "/api/loans", new
            { bookId, memberId });

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        return json.GetProperty("id").GetInt64();
    }

    // TEST 1:
    // Creating a valid book returns 201 and a Location header.
    [Fact]
    public async Task Create_Valid_Book_Returns_201_And_Location()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync( "/api/books", new
            {
                title = "The Botany of Desire",
                author = "Michael Pollan",
                isbn = "9780375760396"
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
    }

    // TEST 2:
    // A blank title returns 400.
    [Fact]
    public async Task Blank_Title_Returns_400()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync( "/api/books", new
            {
                title = "",
                author = "Test Author",
                isbn = "9780375760396"
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // TEST 3:
    // Requesting a book that does not exist returns 404.
    [Fact]
    public async Task Unknown_Book_Returns_404()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/books/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // TEST 4:
    // Deleting an existing book returns 204.
    [Fact]
    public async Task Delete_Book_Returns_204()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var bookId = await CreateBook(client);

        var response = await client.DeleteAsync( $"/api/books/{bookId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    // TEST 5:
    // Borrowing an available book returns 201.
    [Fact]
    public async Task Borrow_Available_Book_Returns_201()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var bookId = await CreateBook(client);
        var memberId = await CreateMember(client);

        var response = await client.PostAsJsonAsync( "/api/loans", new
            {
                bookId,
                memberId
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    // TEST 6:
    // Borrowing the same book twice returns 409.
    [Fact]
    public async Task Borrow_Same_Book_Twice_Returns_409()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var bookId = await CreateBook(client);
        var memberId = await CreateMember(client);

        var firstResponse = await client.PostAsJsonAsync( "/api/loans", new { bookId, memberId });

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        var secondResponse = await client.PostAsJsonAsync( "/api/loans", new { bookId, memberId });

        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    // TEST 7:
    // A member cannot have more than three active loans.
    [Fact]
    public async Task Fourth_Loan_For_Member_Returns_409()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var memberId = await CreateMember(client);

        var book1 = await CreateBook(client, "Book One");
        var book2 = await CreateBook(client, "Book Two");
        var book3 = await CreateBook(client, "Book Three");
        var book4 = await CreateBook(client, "Book Four");

        var response1 = await client.PostAsJsonAsync( "/api/loans",
            new { bookId = book1, memberId });

        var response2 = await client.PostAsJsonAsync( "/api/loans", new { bookId = book2, memberId });

        var response3 = await client.PostAsJsonAsync( "/api/loans", new { bookId = book3, memberId });

        Assert.Equal(HttpStatusCode.Created, response1.StatusCode);
        Assert.Equal(HttpStatusCode.Created, response2.StatusCode);
        Assert.Equal(HttpStatusCode.Created, response3.StatusCode);

        var fourthResponse = await client.PostAsJsonAsync( "/api/loans", new { bookId = book4, memberId });

        Assert.Equal(HttpStatusCode.Conflict, fourthResponse.StatusCode);
    }

    // TEST 8:
    // Returning a loan returns 200.
    [Fact]
    public async Task Return_Loan_Returns_200()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var bookId = await CreateBook(client);
        var memberId = await CreateMember(client);

        var loanId = await BorrowBook( client, bookId, memberId);

        var response = await client.PostAsync( $"/api/loans/{loanId}/return", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
