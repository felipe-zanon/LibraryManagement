using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Models
{
    internal class Magazine : LibraryItem
    {
        public string Publisher { get; set; }
        public DateTime PublishDate { get; set; }
        public int IssueNumber {  get; set; }
        public Magazine(int id, string name, string publisher,
            DateTime publishdate, string location, int issuenumber)  : base(id, name, location)
        {
            Publisher = publisher;
            PublishDate = publishdate;
            IssueNumber = issuenumber;
        }

        public override void DisplayDetails()
        {
            var panel = new Panel(new Markup($"[bold]Newspaper:[/] [cyan]{Name}[/] published by [cyan]{Publisher}[/]") +
                   $"\n[bold]Publish Date:[/] {PublishDate:yyyy-MM-dd}" +
                   $"\n[bold]Issue Number:[/] {IssueNumber}" +
                   $"\n[bold]Location: [green]{Location}[/]")
            {
                Border = BoxBorder.Rounded
            };

            AnsiConsole.Write(panel);
        }
    }
}
