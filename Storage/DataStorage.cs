using System;
using System.IO;
using System.Text.Json;
using CinemaManagement.Models;
using System.Text.Encodings.Web;

namespace CinemaManagement.Storage
{
    /// <summary>
    /// Сохраняет и загружает все данные приложения в JSON-файл.
    /// Благодаря этому фильмы, залы, сеансы и билеты не пропадают
    /// между запусками программы.
    /// </summary>
    public class DataStorage
    {
        private readonly string _filePath;

        public DataStorage(string filePath)
        {
            _filePath = filePath;
        }

        /// <summary>
        /// Сохраняет данные в файл. Возвращает true, если всё получилось.
        /// </summary>
        public bool Save(AppData data)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    // Не заменять русские буквы кодами \uXXXX — файл будет читаться как обычный текст
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                string json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(_filePath, json);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не удалось сохранить данные: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Загружает данные из файла. Если файла нет (первый запуск)
        /// или он повреждён — возвращает пустые данные,
        /// чтобы программа всё равно смогла запуститься.
        /// </summary>
        public AppData Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return new AppData();
                }

                string json = File.ReadAllText(_filePath);
                AppData data = JsonSerializer.Deserialize<AppData>(json);

                if (data == null)
                {
                    return new AppData();
                }
                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Файл данных повреждён, начинаем с пустых данных: " + ex.Message);
                return new AppData();
            }
        }
    }
}