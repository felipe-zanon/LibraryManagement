using LibraryManagement.Controllers;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace LibraryManagement
{
    internal class UserInterface
    {
        private readonly BooksController _booksController = new();
        private readonly NewsPaperController _newsPaperController = new();
        private readonly MagazineController _magazineController = new();

        internal void MainMenu()
        {
            while (true)
            {
                Console.Clear();

                var actionChoice = AnsiConsole.Prompt(
                    new SelectionPrompt<Enums.MenuOption>()
                    .Title("What do you want to do next?")
                    .AddChoices(Enum.GetValues<Enums.MenuOption>()));

                var itemChoice = AnsiConsole.Prompt(
                    new SelectionPrompt<Enums.ItemType>()
                    .Title("Select the type of the item: ")
                    .AddChoices(Enum.GetValues<Enums.ItemType>()));

                switch (actionChoice)
                {
                    case Enums.MenuOption.ViewBooks:
                        ViewItems(itemChoice);
                        break;
                    case Enums.MenuOption.AddBook:
                        AddItems(itemChoice);
                        break;
                    case Enums.MenuOption.DeleteBook:
                        DeleteItems(itemChoice);
                        break;
                }

                    

            }
        }

        private void ViewItems(Enums.ItemType itemType)
        {
            switch (itemType)
            {
                case Enums.ItemType.Book:
                    _booksController.viewItems();
                    break;
                case Enums.ItemType.Magazine:
                    _magazineController.viewItems();
                    break;
                case Enums.ItemType.Newspaper:
                    _newsPaperController.viewItems();
                    break;

            }
        }

        private void AddItems(Enums.ItemType itemType)
        {
            switch (itemType)
            {
                case Enums.ItemType.Book:
                    _booksController.addItems();
                    break;
                case Enums.ItemType.Magazine:
                    _magazineController.addItems();
                    break;
                case Enums.ItemType.Newspaper:
                    _newsPaperController.addItems();
                    break;

            }
        }

        private void DeleteItems(Enums.ItemType itemType)
        {
            switch (itemType)
            {
                case Enums.ItemType.Book:
                    _booksController.deleteItems();
                    break;
                case Enums.ItemType.Magazine:
                    _magazineController.deleteItems();
                    break;
                case Enums.ItemType.Newspaper:
                    _newsPaperController.deleteItems();
                    break;

            }
        }

    }
}

    

