using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GameKit.Tables
{
    // 테이블 행 묶음. 클래스 이름 = 파일 이름(XXTable → XXTable.json)이라 처음 부를 때 그 파일을 한 번 읽는다.
    // 파일은 TableFile 봉투(table·version·notes·rows). 문자열 칸은 enum으로 읽는다("manual" → Manual)
    public sealed class TableSet
    {
        private static readonly JsonSerializerSettings k_Settings = new JsonSerializerSettings { Converters = { new StringEnumConverter() } };

        private readonly Func<string, string> m_readText;
        private readonly Dictionary<Type, Loaded> m_loaded = new Dictionary<Type, Loaded>();

        // readText: 테이블 이름 → JSON 문자열(Unity는 Resources, 테스트는 파일)
        public TableSet(Func<string, string> readText)
        {
            m_readText = readText;
        }

        // 파일 행 순서 그대로
        public IReadOnlyList<T> GetAll<T>() where T : Table
        {
            return (IReadOnlyList<T>)Load<T>().Rows;
        }

        public T Get<T>(string id) where T : Table<string>
        {
            return Find<T>(id);
        }

        public T Get<T>(int id) where T : Table<int>
        {
            return Find<T>(id);
        }

        private T Find<T>(object id) where T : Table
        {
            if (!Load<T>().ByKey.TryGetValue(id, out Table row))
            {
                throw new KeyNotFoundException($"{typeof(T).Name}에 Id '{id}' 행이 없다.");
            }

            return (T)row;
        }

        private Loaded Load<T>() where T : Table
        {
            if (m_loaded.TryGetValue(typeof(T), out Loaded loaded))
            {
                return loaded;
            }

            string name = typeof(T).Name;
            TableFile<T> file = JsonConvert.DeserializeObject<TableFile<T>>(m_readText(name), k_Settings);

            if (file.Table != name)
            {
                throw new InvalidOperationException($"{name}.json의 table 값 '{file.Table}'이 클래스 이름과 다르다.");
            }

            Dictionary<object, Table> byKey = new Dictionary<object, Table>();

            foreach (T row in file.Rows)
            {
                if (row.Key == null || Equals(row.Key, "") || !byKey.TryAdd(row.Key, row))
                {
                    throw new InvalidOperationException($"{name}의 Id '{row.Key}'가 비었거나 겹친다.");
                }
            }

            loaded = new Loaded(file.Rows, byKey);
            m_loaded[typeof(T)] = loaded;
            return loaded;
        }

        private sealed class Loaded
        {
            public IList Rows { get; }
            public Dictionary<object, Table> ByKey { get; }

            public Loaded(IList rows, Dictionary<object, Table> byKey)
            {
                Rows = rows;
                ByKey = byKey;
            }
        }
    }
}
