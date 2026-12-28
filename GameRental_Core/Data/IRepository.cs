using System.Collections.Generic;
using GameRental_Core.Models;

namespace GameRental_Core.Data;

// Что умеет хранилище записей любого вида. Окна работают с ним и ничего не знают про SQL
public interface IRepository<T> where T : Entity
{
    List<T> GetAll();
    void Add(T item);
    void Update(T item);
    void Delete(int id);
}
