using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public interface IModel
    {
        /// <summary>
        /// Изменеине книги
        /// </summary>
        event Action<IReadOnlyList<BookDTO>> BooksChanged;
        /// <summary>
        /// Изменение корзины
        /// </summary>
        event Action<BusketDTO> BasketChanged;

        /// <summary>
        /// Получение книг
        /// </summary>
        /// <returns>Список книг</returns>
        IReadOnlyList<BookDTO> GetBooks();

        /// <summary>
        /// Получение книги по идентификатору
        /// </summary>
        /// <param name="id">Id книги</param>
        /// <returns></returns>
        BookDTO GetBookById(int id);

        /// <summary>
        /// Добавление книги
        /// </summary>
        /// <param name="book">Экзепляр книги</param>
        void AddBook(BookDTO book);

        /// <summary>
        /// Изменение книги
        /// </summary>
        /// <param name="book">Экземпляр книги</param>
        void UpdateBook(BookDTO book);

        /// <summary>
        /// Удаление книги
        /// </summary>
        /// <param name="id">Id книги</param>
        void DeleteBook(int id);

        /// <summary>
        /// Поиск книги по автору
        /// </summary>
        /// <param name="author">Автор</param>
        /// <returns></returns>
        IReadOnlyList<BookDTO> FindByAuthor(string author);

        /// <summary>
        /// Группировка книг по жанру
        /// </summary>
        /// <returns>Отгруппированный список</returns>
        IReadOnlyList<GenreGroupDTO> GroupByGenre();

        /// <summary>
        /// Сортировка книг по цене
        /// </summary>
        void SortByPrice();

        /// <summary>
        /// Добавление книги в корзину
        /// </summary>
        /// <param name="bookId">Id книги</param>
        void AddToBasket(int bookId);

        /// <summary>
        /// Отчистка корзины
        /// </summary>
        void ClearBasket();

        /// <summary>
        /// Получение корзины
        /// </summary>
        /// <returns>Список корзины</returns>
        BusketDTO GetBasket();
    }
}
