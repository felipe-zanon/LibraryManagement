using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Models
{
    internal class Newspaper : LibraryItem
    {
        public string Publisher { get; set; }
        public DateTime PublishDate { get; set; }
        public Newspaper(int id, string name, string publisher,DateTime publishdate,
              string location) : base(id, name, location)
        {
            Publisher = publisher;
            PublishDate = publishdate;
        }

        public override void DisplayDetails()
        {
            var panel = new Panel(new Markup($"[bold]Newspaper:[/] [cyan]{Name}[/] published by [cyan]{Publisher}[/]") +
                    $"\n[bold]Publish Date:[/] {PublishDate:yyyy-MM-dd}" +
                    $"\n[bold]Location: [green]{Location}[/]")
            {
                Border = BoxBorder.Rounded
            };

            AnsiConsole.Write(panel);
        }
    }
}
