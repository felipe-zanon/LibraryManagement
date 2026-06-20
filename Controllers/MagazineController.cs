using LibraryManagement.Models;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Controllers
{
    internal class MagazineController : IBaseController
    {
        public void viewItems()
        {
            var table = new Table();
            table.Border(TableBorder.Rounded);

            table.AddColumn("[yellow]ID: [/]");
            table.AddColumn("[yellow]Name: [/]");
            table.AddColumn("[yellow]Publisher: [/]");
            table.AddColumn("[yellow]Publish date: [/]");
            table.AddColumn("[yellow]Location: [/]");
            table.AddColumn("[yellow]Issue number: [/]");

            var magazines = MockDB.LibraryItems.OfType<Magazine>();

            foreach(var magazine in magazines)
            {
                table.AddRow(
                    magazine.Id.ToString(),
                    $"[cyan]{magazine.Name}[/]",
                    $"[cyan]{magazine.Publisher}[/]",
                    $"[cyan]{magazine.PublishDate}[/]",
                    $"[cyan]{magazine.Location}[/]",
                    magazine.IssueNumber.ToString()
                    );
            }

            AnsiConsole.Write(table);

            AnsiConsole.MarkupLine("Press any key to continue");
            Console.ReadKey();
        }

        public void deleteItems()
        {
            var magazines = MockDB.LibraryItems.OfType< Magazine>().ToList();
            if (magazines.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]No books avaiable to delete: [/]");
                Console.ReadKey();
                return;
            }

            //Lista de revistas para deletar
            var magazinetoDelete = AnsiConsole.Prompt(
                new SelectionPrompt<Magazine>().Title
                ("Select a [red]magazine[/] to delete:").
                UseConverter(m => $"{m.Name}")
                .AddChoices(magazines));

            if (MockDB.LibraryItems.Remove(magazinetoDelete))
            {
                AnsiConsole.MarkupLine("[red]Magazine deleted![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[red]magazine not found[/]");
            }

            AnsiConsole.MarkupLine("Press any key to continue:");
            Console.ReadKey();
        }

        public void addItems()
        {
            //Mostramos a mensagem e armazenamos a resposta string na var title
            var title = AnsiConsole.Ask<string>("Enter the [green]title[/] of the book to add:");
            var publisher = AnsiConsole.Ask<string>("Enter the [green]publisher[/] of the book: ");
            var publishdate = AnsiConsole.Ask<DateTime>("Enter the [green]publish date[/] of the book: ");
            var issuenumber = AnsiConsole.Ask<int>("Enter the [green]issue number[/] of the book: ");
            var location = AnsiConsole.Ask<string>("Enter the [green]location[/] of the book: ");

            //Checa se o livro ja esta na lista
            if (MockDB.LibraryItems.OfType<Magazine>().Any(m => m.Name.Equals(title, StringComparison.OrdinalIgnoreCase)))
            {
                AnsiConsole.MarkupLine("[red]This magazine already exists.[/]");
            }
            else
            {
                var newMagazine = new Magazine(MockDB.LibraryItems.Count + 1, title, publisher, publishdate, location, issuenumber);
                MockDB.LibraryItems.Add(newMagazine);
                AnsiConsole.MarkupLine("[green]Magazine added![/]");
            }

            AnsiConsole.MarkupLine("Press any key to continue:");
            Console.ReadKey();
        }
    }
}
