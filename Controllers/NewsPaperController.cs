using LibraryManagement.Models;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Controllers
{
    internal class NewsPaperController : IBaseController
    {
        public void addItems()
        {
            //Mostramos a mensagem e armazenamos a resposta string na var title
            var title = AnsiConsole.Ask<string>("Enter the [green]title[/] of the book to add:");
            var publisher = AnsiConsole.Ask<string>("Enter the [green]publisher[/] of the book: ");
            var publishDate = AnsiConsole.Ask<DateTime>("Enter the [green]publish date[/] of the book: ");
            var location = AnsiConsole.Ask<string>("Enter the [green]location[/] of the book: ");

            //Checa se o livro ja esta na lista
            if (MockDB.LibraryItems.OfType<Newspaper>().Any(n => n.Name.Equals(title, StringComparison.OrdinalIgnoreCase)))
            {
                AnsiConsole.MarkupLine("[red]This newspaper already exists.[/]");
            }
            else
            {
                var newNewspaper = new Newspaper(MockDB.LibraryItems.Count + 1, title, publisher, publishDate, location);
                MockDB.LibraryItems.Add(newNewspaper);
                AnsiConsole.MarkupLine("[green]Newspaper added![/]");
            }

            AnsiConsole.MarkupLine("Press any key to continue:");
            Console.ReadKey();
        }

        public void deleteItems()
        {
            if (MockDB.LibraryItems.OfType<Newspaper>().Count() == 0)
            {
                AnsiConsole.MarkupLine($"[red]No newspapers to delete!");
                Console.ReadKey();
                return;
            }

            var newspapertoDelete = AnsiConsole.Prompt(
                new SelectionPrompt<Newspaper>()
                .Title("Select a [green]newspaper[/] to delete: ")
                .UseConverter(n => $"{n.Name} (Published on {n.PublishDate:yyyy-MM-DD}")
                .AddChoices(MockDB.LibraryItems.OfType<Newspaper>()));

            if (MockDB.LibraryItems.Remove(newspapertoDelete))
            {
                AnsiConsole.MarkupLine($"[red]Newspaper deleted![/]");
            }
            else
            {
                AnsiConsole.MarkupLine($"[red]Newspaper not found.[/]");
            }

            AnsiConsole.MarkupLine("Press any key to continue: ");
            Console.ReadKey();
        }

        public void viewItems()
        {
            var table = new Table();

            table.Border(TableBorder.Rounded);
            table.AddColumn("[yellow]ID[/]");
            table.AddColumn("[yellow]Title[/]");
            table.AddColumn("[yellow]Publisher[/]");
            table.AddColumn("[yellow]Publish Date[/]");
            table.AddColumn("[yellow]Location[/]");

            var newspapers = MockDB.LibraryItems.OfType<Newspaper>();

            foreach (var newspaper in newspapers)
            {
                table.AddRow(
                    newspaper.Id.ToString(),
                    $"[cyan]{newspaper.Name}[/]",
                    $"[cyan]{newspaper.Publisher}[/]",
                    $"[cyan]{newspaper.PublishDate:yyyy-MM-DD}[/]",
                    $"[cyan]{newspaper.Location}[/]");
            }

            AnsiConsole.Write(table);
            AnsiConsole.MarkupLine("Press any key to continue:");
            Console.ReadKey();
        }
    }
}
