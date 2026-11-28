using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public interface IView
    {
        /// <summary>
        /// Добавление книги
        /// </summary>
        event Action AddBookEv;
        /// <summary>
        /// Изменение книги
        /// </summary>
        event Action<int> EditBookEv;
        /// <summary>
        /// Удаление книги
        /// </summary>
        event Action<int> DeleteBookEv;
        /// <summary>
        /// Поиск книг по автору
        /// </summary>
        event Action<string> BookFindByAuthorEv;
        /// <summary>
        /// Группировка книг по жанрам
        /// </summary>
        event Action GroupByGenreEv;
        /// <summary>
        /// Сортировка книг по цене
        /// </summary>
        event Action SortByPriceEv;
        /// <summary>
        /// Добавление книги в корзину
        /// </summary>
        event Action<int> AddToBasketEv;
        /// <summary>
        /// Просмотр коризны
        /// </summary>
        event Action ShowBasketEv;
        /// <summary>
        /// Очистка корзины
        /// </summary>
        event Action ClearBasketEv;
        /// <summary>
        /// Показ книг
        /// </summary>
        event Action ShowBooksEv;

        /// <summary>
        /// Открытие окна изменение книги
        /// </summary>
        /// <param name="book">Экзепляр книги</param>
        /// <returns></returns>
        BookDTO ShowBookDialog(BookDTO? book);

        /// <summary>
        /// Показ книг
        /// </summary>
        /// <param name="books">Список книг</param>
        void DisplayBooks(IReadOnlyList<BookDTO> books);

        /// <summary>
        /// Показ группированых книг
        /// </summary>
        /// <param name="groups">Список книг</param>
        void DisplayGroups(IReadOnlyList<GenreGroupDTO> groups);

        /// <summary>
        /// Показ корзины
        /// </summary>
        /// <param name="basket">Список книг в корзине</param>
        void DisplayBasket(BusketDTO basket);

        /// <summary>
        /// Добавление элементов в корзину
        /// </summary>
        /// <param name="basket">Список книг в корзине</param>
        void UpdateBasket(BusketDTO basket);

        /// <summary>
        /// Открытие окна с сообщением
        /// </summary>
        /// <param name="message">Сообщение</param>
        void ShowMessage(string message);
    }
}
