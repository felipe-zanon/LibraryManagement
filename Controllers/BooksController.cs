using LibraryManagement.Models;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Controllers
{
    internal class BooksController : BaseController, IBaseController
    {

        public void viewItems()
        {
            var table = new Table();
            table.Border(TableBorder.Rounded);

            table.AddColumn("[yellow]ID: [/]");
            table.AddColumn("[yellow]Title: [/]");
            table.AddColumn("[yellow]Author: [/]");
            table.AddColumn("[yellow]Category: [/]");
            table.AddColumn("[yellow]Location: [/]");
            table.AddColumn("[yellow]Pages: [/]");

            //filtrando apenas books
            var books = MockDB.LibraryItems.OfType<Book>();

            //Loop para mostrar cada livro
            foreach (var book in books)
            {
                table.AddRow(
                    book.Id.ToString(),
                    $"[cyan]{book.Name}[/]",
                    $"[cyan]{book.Author}[/]",
                    $"[green]{book.Category}[/]",
                    $"[blue]{book.Location}[/]",
                    book.Pages.ToString()
                    );
            }

            AnsiConsole.Write(table);

            AnsiConsole.MarkupLine("Press any key to continue:");
            Console.ReadKey();
        }

        public void addItems()
        {
            //Mostramos a mensagem e armazenamos a resposta string na var title
            var title = AnsiConsole.Ask<string>("Enter the [green]title[/] of the book to add:");
            var pages = AnsiConsole.Ask<int>("Enter the [green]number of pages[/] of the book: ");
            var author = AnsiConsole.Ask<string>("Enter the [green]author[/] of the book: ");
            var category = AnsiConsole.Ask<string>("Enter the [green]category[/] of the book: ");
            var location = AnsiConsole.Ask<string>("Enter the [green]location[/] of the book: ");

            //Checa se o livro ja esta na lista
            if (MockDB.LibraryItems.OfType<Book>().Any(b => b.Name.Equals(title, StringComparison.OrdinalIgnoreCase)))
            {
                DisplayMessage("Book already exists!", "red");
            }
            else
            {
                var newBook = new Book(MockDB.LibraryItems.Count + 1, title, author, category, location, pages);
                MockDB.LibraryItems.Add(newBook);
                DisplayMessage("Book added successfully", "green");
            }

            DisplayMessage("Press any key to continue. ");
            Console.ReadKey();
        }

        public void deleteItems()
        {
            var books = MockDB.LibraryItems.OfType<Book>().ToList();
            if (books.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No books avaiable to delete");
                Console.ReadKey();
                return;
            }

            //Mostrar uma lista de livros e deixar o usuario escolher qual será deleta
            var booktoDelete = AnsiConsole.Prompt(
                new SelectionPrompt<Book>()
                .Title("Select a [red]book[/] to delete:").
                UseConverter(b => $"{b.Name}")
                .AddChoices(books));

            if (ConfirmDeletion(booktoDelete.Name))
            {
                if (MockDB.LibraryItems.Remove(booktoDelete))
                {
                    DisplayMessage("Book deleted!", "red");
                }
                else
                {
                    DisplayMessage("Book not found", "red");
                }
            }
            else
            {
                DisplayMessage("Deletion canceled", "red");
            }


            AnsiConsole.MarkupLine("Press any key to continue:");
            Console.ReadKey();
        }

       
        
       

        
        
    }
}
