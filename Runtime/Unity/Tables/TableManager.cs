using System.Collections.Generic;
using UnityEngine;
using GameKit.Singleton;

namespace GameKit.Tables
{
    // Resources/Data/<XXTable>.json을 읽는 TableSet을 들고 있다. 엔진 없는 코드에는 Tables를 그대로 넘긴다
    public sealed class TableManager : MonoSingleton<TableManager>
    {
        private const string k_RootPath = "Data";

        public TableSet Tables { get; } = new TableSet(ReadText);

        public IReadOnlyList<T> GetAll<T>() where T : Table
        {
            return Tables.GetAll<T>();
        }

        public T Get<T>(string id) where T : Table<string>
        {
            return Tables.Get<T>(id);
        }

        public T Get<T>(int id) where T : Table<int>
        {
            return Tables.Get<T>(id);
        }

        private static string ReadText(string tableName)
        {
            return Resources.Load<TextAsset>($"{k_RootPath}/{tableName}").text;
        }
    }
}
