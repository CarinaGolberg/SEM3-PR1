using SEM3_PR1_MODEL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PR1_SEM3_LOGIC
{
    /// <summary>
    /// Логика работы с библиотекой ядовитых растений.
    /// Реализация CRUD операций: create, read, upgrade, delete.
    /// Две бизнес-функции: 1. Группировка по уровню токсичности. 2. Поиск по токсичной части.
    /// </summary>
    public class PPLibraryLogic
    {
        private readonly List<PoisonousPlant> plants = new List<PoisonousPlant>();

        /// <summary>
        /// Создаёт библиотеку с предзаполненным списком растений (сад Алник).
        /// </summary>
        public PPLibraryLogic() 
        {
            // Начальный список растений
            plants.Add(new PoisonousPlant
            {
                Id = 1,
                Name = "Белладонна",
                LatinName = "Atropa belladonna",
                NativeRegion = "Паслёновые",
                Toxin = "Плод",
                DangerLevel = "Высокая",
                Symptoms = "Галлюцинации, паралич дыхания",
            });

            plants.Add(new PoisonousPlant
            {
                Id = 2,
                Name = "Наперстянка пурпурная",
                LatinName = "Digitalis purpurea",
                NativeRegion = "Подорожниковые",
                Toxin = "Семена",
                DangerLevel = "Средняя",
                Symptoms = "Нарушение сердечного ритма",
            });

            plants.Add(new PoisonousPlant
            {
                Id = 3,
                Name = "Бругмансия",
                LatinName = "Brugmansia",
                NativeRegion = "Паслёновые",
                Toxin = "Семена",
                DangerLevel = "Высокий",
                Symptoms = "Тошнота, судороги",
            });
        }

        /// <summary>
        /// CREATE -> добавить новое растение.
        /// </summary>
        public void AddPlant(int id, string name, string latinName, string nativeRegion, string toxin, string dangerLevel, string symptoms)
        {
            var plant = new PoisonousPlant
            {
                Id = id,
                Name = name,
                LatinName = latinName,
                NativeRegion = nativeRegion,
                Toxin = toxin,
                DangerLevel = dangerLevel,
                Symptoms = symptoms, 
            };
            plants.Add(plant);
        }

        /// <summary>
        /// Проверка Id на уникальность.
        /// </summary>
        /// <param name="id">Id для проверки</param>
        /// <param name="excludeId">исключение для текущего растения (например, при редактировании)</param>
        /// <returns></returns>
        public bool ExistsId(int id, int? excludeId = null)
        {
            return plants.Any(p => p.Id == id && p.Id != excludeId);
        }

        /// <summary>
        /// READ -> получить список растений или растение по Id.
        /// </summary>
        public List<PoisonousPlant> GetAllPlants() => plants;
        public PoisonousPlant GetPlantById(int id) => plants.FirstOrDefault(p => p.Id == id); //FOD - LINQ-запрос, возвр. 1-ый эл-т по=>ти/знач-ие по умолч.

        /// <summary>
        /// UPGRADE -> изменить характеристики растения.
        /// </summary>
        public bool UpdatePlant(int id, string name, string latinName, string nativeRegion, string toxin, string dangerLevel, string symptoms)
        {
            var plant = GetPlantById(id);
            if (plant == null) return false;

            plant.Name = name;
            plant.LatinName = latinName;
            plant.NativeRegion = nativeRegion;
            plant.Toxin = toxin;
            plant.DangerLevel = dangerLevel;
            plant.Symptoms = symptoms;
            return true;
        }

        /// <summary>
        /// DELETE -> удалить растение.
        /// </summary>
        public bool DeletePlant(int id)
        {
            var plant = GetPlantById(id);
            if (plant == null) return false;
            plants.Remove(plant);
            return true;
        }

        /// <summary>
        /// Бизнес-функция 1: Группировка по уровню токсичности.
        /// </summary>
        public Dictionary<string, List<PoisonousPlant>> GroupByDangerLevel()
        {
            return plants.GroupBy(p => p.DangerLevel).ToDictionary(g => g.Key, g => g.ToList());
        }

        /// <summary>
        /// Бизнес-функция 2: Поиск растения по токсичной части.
        /// </summary>
        public List<PoisonousPlant> FindByToxin(string toxin)
        {
            return plants.Where(p => p.Toxin.ToLower().Contains(toxin.ToLower())).ToList();
        }
    }
}
// 30. public PoisonousPlant GetPlantById(int id) => plants.FirstOrDefault(x => x.Id == id) - этот метод ищет растение по его Id.
//FirstOrDefault(...) — это метод LINQ: 1)проходит по списку plants. 2)ищет первый элемент, у которого b.Id == id.
//3)если такой элемент найден → возвращает его. 4)если нет → возвращает null (так как используется OrDefault).

// 63. plants.GroupBy(b => b.Genre) — LINQ: проходит по коллекции plants и группирует элементы по ключу b.DangerLevel.
//Возвращает IEnumerable<IGrouping<string, PoisonousPlant>>. Каждый IGrouping содержит Key (класс опасности) и перечисление растений этой группы.
//.ToDictionary(g => g.Key, g => g.ToList()) — Преобразует набор групп в Dictionary<string, List<PoisonousPlant>>, где:
//ключ — название класса опасности (g.Key), значение — список растений в этой группе (g.ToList()).
//Результат: словарь, где для каждого класса опасности — список растений.

// 69. b.Toxin.ToLower().Contains(toxin.ToLower()) — делает поиск подстроки: если в Toxin содержится подстрока toxin (без учёта регистра благодаря ToLower()), то книга подходит.
//.Where(...).ToList() — фильтрует и возвращает материализованный List<PoisonousPlants>.
//Результат: список результат, у которых в поле Toxin встречается заданная подстрока.