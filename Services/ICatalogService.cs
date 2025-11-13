using BookmasterServer.Controllers.Request;
using BookmasterServer.Controllers.DTO;

namespace BookmasterServer.Services
{
    //с точки зрения архитектуры это не совсем правильная
    //реализация здесь всесто PageDTO и searchBookRequest Должны быть другие объекты
    //но из-за простоты решения и нехватки времени для реализации маппера
    //покачто будет такое решение.
    public interface ICatalogService
    {
        Task<PageDTO> SearchBooks(SearchBookRequest searchBookRequest);
    }
}