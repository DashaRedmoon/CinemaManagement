using CinemaManagement.Models;
using CinemaManagement.Storage;

namespace CinemaManagement.Managers
{
    // Управляет залами: список, поиск по Id, добавление.
    public class HallManager
    {
        private readonly AppData _data;
        private readonly DataStorage _storage;

        public HallManager(AppData data, DataStorage storage)
        {
            _data = data;
            _storage = storage;
        }

        // Возвращает все залы.
        public List<Hall> GetAll()
        {
            return _data.Halls;
        }

        // Ищет зал по Id. Если не найден — возвращает null.
        public Hall? GetById(int id)
        {
            foreach (Hall hall in _data.Halls)
            {
                if (hall.Id == id)
                {
                    return hall;
                }
            }
            return null;
        }

        // Добавляет новый зал и сразу сохраняет данные в файл.
        public Hall Add(string name, int rows, int seatsPerRow)
        {
            Hall hall = new Hall();
            hall.Id = GetNextId();
            hall.Name = name;
            hall.Rows = rows;
            hall.SeatsPerRow = seatsPerRow;

            _data.Halls.Add(hall);
            _storage.Save(_data);

            return hall;
        }

        // Возвращает максимальный из существующих Id + 1.
        private int GetNextId()
        {
            int maxId = 0;
            foreach (Hall hall in _data.Halls)
            {
                if (hall.Id > maxId)
                {
                    maxId = hall.Id;
                }
            }
            return maxId + 1;
        }
    }
}