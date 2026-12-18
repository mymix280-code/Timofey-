using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PatsankiLeaderboard : MonoBehaviour
{
    [System.Serializable]
    public struct Entry
    {
        public string name;
        public int score;
        public string status;
    }

    private static readonly string[] Names =
    {
        "Алина", "Вика", "Даша", "Кристина", "Лиза", "Марина", "Настя",
        "Оля", "Полина", "Света", "Таня", "Юля", "Катя", "Вероника", "Диана", "Соня"
    };

    private static readonly string[] Statuses =
    {
        "В топе", "На грани", "Спала на парте", "Спрятала шпору", "Под присмотром", "Легенда класса"
    };

    public List<Entry> Entries { get; private set; } = new List<Entry>();

    private void Start()
    {
        Regenerate();
    }

    public void Regenerate()
    {
        int count = Random.Range(6, 16);
        var pool = Names.OrderBy(_ => Random.value).Take(count).ToList();

        Entries.Clear();
        for (int i = 0; i < count; i++)
        {
            Entries.Add(new Entry
            {
                name = pool[i],
                score = Random.Range(10, 100),
                status = Statuses[Random.Range(0, Statuses.Length)]
            });
        }

        Entries = Entries.OrderByDescending(e => e.score).ToList();
    }
}
