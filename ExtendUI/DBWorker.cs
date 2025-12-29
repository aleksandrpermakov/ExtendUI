using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ExtendUI
{
    internal class DBWorker
    {
        private string connection_string;
        private string db_provider;
        private List<object> fields_lst;
        private string query;
        private string query_init_data;
        private string query_save_data;
        private string query_sandbox;
        private List<string> Lst_alias;
        public string Query_sandbox { get { return query_sandbox; } }
        private string db_filename;
        public string Db_filename { get { return db_filename; } }
        private string storageName;
        public string StorageName { get { return storageName; } }
        private int tableCounter;
        public DBWorker(string db_filename, params object[] _fields) // конструктор1
        {
            connection_string = $"Data Source = {db_filename};";
            query = $"CREATE TABLE IF NOT EXISTS Store (id INTEGER PRIMARY KEY AUTOINCREMENT ";
            query_init_data = $"INSERT INTO Store (";
            //query_init_data = $"INSERT INTO Store VALUES (";
            //fields_lst = new List<object>();
            fields_lst = _fields.ToList();
            query_sandbox = string.Empty;
        }
        public DBWorker(string db_filename)  // конструктор2
        {
            // Метод по проверке корректности
            // файла-ханилища: использует корректный или создаёт другой
            connection_string = $"Data Source = {db_filename};";
            this.db_filename = db_filename;
        }

        public void DropTable()  // удалить таблицу
        {
            string query_drop = $"DROP TABLE IF EXISTS Store;";
            using (SQLiteConnection conn = new SQLiteConnection(connection_string))
            {
                conn.Open();
                query_sandbox += $"\r\n{query_drop}";
                SQLiteCommand cmd_drop = new SQLiteCommand(query_drop, conn);
                cmd_drop.ExecuteNonQuery();
            }
        }
        private void GetTableName() 
        {
            // Формирует tableCounter _XXXXXX
            // DataTable_XXXXXX
            // UserInputTable_XXXXXX
            string query_countOfDataTables =
                "SELECT COUNT(name) FROM sqlite_master WHERE name like 'DataTable_%';";
            using (SQLiteConnection conn = new SQLiteConnection(connection_string))
            {
                conn.Open();
                SQLiteCommand cmd_getTables = new SQLiteCommand(query_countOfDataTables, conn);
                int.TryParse(cmd_getTables.ExecuteScalar().ToString(), out tableCounter);
                tableCounter++;
                // Вариант использования Convert
                // tableCounter = Convert.ToInt32(cmd_getTables.ExecuteScalar());
            }
        }
        public void InitStorage02(string storageName, params object[] _fields)
        {
            // Метод по проверке корректности имени таблицы
            GetTableName();
            string DataTable = $"DataTable_{tableCounter}";
            string UserInputTable = $"UserInputTable_{tableCounter}";
            ;
            string query_dataTable = $"CREATE TABLE IF NOT EXISTS" +
                $" {DataTable} (id INTEGER PRIMARY KEY AUTOINCREMENT ";
            for (int i = 0; i < _fields.Length; i++)
            {
                // Функционал для определения типа и корректного сохранения
                query_dataTable += $", colunm_{i} BLOB ";
            }
            query_dataTable += ");";
            string query_userInputTable = $"CREATE TABLE IF NOT EXISTS {UserInputTable} " +
                $"(id INTEGER PRIMARY KEY AUTOINCREMENT," +
                $" name varchar," +  
                $" x int," +
                $" y int," +
                $" alias varchar);";
            //  INSERT INTO UserInputTable_1(name, x, y, alias)
            //VALUES
            //('11', 159, 178, '1'),
            //('22', 179, 178, '2'),
            //('33', 199, 178, '3');
            string query_init_names = $"INSERT INTO {UserInputTable} (name, x, y, alias) " +
                $"VALUES {DataUserInputTable(storageName, _fields)}"; 
                
                
            using (SQLiteConnection conn = new SQLiteConnection(connection_string))
            {
                conn.Open();
                SQLiteCommand cmd_DT = new SQLiteCommand(query_dataTable, conn);
                SQLiteCommand cmd_UI = new SQLiteCommand(query_userInputTable, conn);
                SQLiteCommand cmd_UI_insert = new SQLiteCommand(query_init_names, conn);
                cmd_DT.ExecuteNonQuery();
                cmd_UI.ExecuteNonQuery();
                cmd_UI_insert.ExecuteNonQuery();
            }
        }
        //SELECT DISTINCT alias FROM UserInputTable_13 
        public string GetAlias (string tableName) // запрос на алиас
        {
            string result = "SELECT DISTINCT alias FROM";
            return result;
        }
        public List<string> RiderBd () // select name From UserInputTable_1;
        {
            using (SQLiteConnection conn = new SQLiteConnection(connection_string))
            {
                conn.Open();
                string cmdGetalias = $"SELECT name FROM UserInputTable_1;"; 
                SQLiteCommand cmd_GA = new SQLiteCommand(cmdGetalias, conn);
                cmd_GA.ExecuteNonQuery();
                SQLiteDataReader read = cmd_GA.ExecuteReader();
                while (read.Read())
                {
                    Lst_alias.Add(read.GetString(0));
                }
            }
            return Lst_alias;
        }
        public List<string> GetAliasList(string tableName)
        { 
            List<string> result = new List<string>();
            return result;
        }
        string DataUserInputTable (string storageName, object[] _fields)
        {
            string result = string.Empty;
            for (int i = 0; i < _fields.Length; i++)
            {
                result += $"('{((UserInput)_fields[i]).GetValueName()}'," +
                $"{((UserInput)_fields[i]).GetX()}," +
                $"{((UserInput)_fields[i]).GetY()}," +
                $"'{storageName}'),";
            }
            result = result.Trim(',');
            result += ';';
                return result;
        }
        public void InitStorage(string storageName, params object[] _fields)
        {
            // Метод по проверке корректности имени таблицы
            this.storageName = storageName;
            query = $"CREATE TABLE IF NOT EXISTS {storageName} (id INTEGER PRIMARY KEY AUTOINCREMENT ";
            for (int i = 0; i < _fields.Length; i++)
            {
                // Функционал для определения типа и корректного сохранения
                query += $", colunm_{i} BLOB ";
                //fields_lst.Add(_fields[i]);
            }
            query += ");";
            using (SQLiteConnection conn = new SQLiteConnection(connection_string))
            {
                conn.Open();
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
        }

        public void SaveSetOfObject(string storageName, params object[] _fields)
        {
            // Доработать!!!
            InitStorage(storageName, _fields);
            query_save_data = $"INSERT INTO Store (";
            for (int i = 0; i < _fields.Length; i++)
            {
                query_save_data += $"colunm_{i},";
                fields_lst.Add(_fields[i]);
            }
            query_save_data = query_save_data.Trim(',');
            query_save_data += ") VALUES (";
            using (SQLiteConnection conn = new SQLiteConnection(connection_string))
            {
                conn.Open();
                for (int i = 0; i < fields_lst.Count; i++)
                {
                    query_init_data += $"@colunm_{i},";
                }
                query_init_data = query_init_data.Trim(',');
                query_init_data += ");";
                SQLiteCommand cmd_add = new SQLiteCommand(query_init_data, conn);
                for (int i = 0; i < fields_lst.Count; i++)
                {
                    cmd_add.Parameters.Add(new SQLiteParameter($"@colunm_{i}", fields_lst[i]));
                }
                query_sandbox += $"\r\n{query_init_data}";
                cmd_add.ExecuteNonQuery();
            }
            fields_lst.Clear();
        }
        public void initDB_sqlite(params object[] _fields)
        {
            for (int i = 0; i < _fields.Length; i++)
            {
                query += $", colunm_{i} BLOB ";
                query_init_data += $"colunm_{i},";
                fields_lst.Add(_fields[i]);
            }
            query += ");";
            query_init_data = query_init_data.Trim(',');
            query_init_data += ") VALUES (";
            using (SQLiteConnection conn = new SQLiteConnection(connection_string))
            {
                conn.Open();
                query_sandbox += $"\r\n{query}";
                SQLiteCommand cmd_init = new SQLiteCommand(query, conn);
                cmd_init.ExecuteNonQuery();

                for (int i = 0; i < fields_lst.Count; i++)
                {
                    query_init_data += $"@colunm_{i},";
                }
                query_init_data = query_init_data.Trim(',');
                query_init_data += ");";
                SQLiteCommand cmd_add = new SQLiteCommand(query_init_data, conn);
                for (int i = 0; i < fields_lst.Count; i++)
                {
                    cmd_add.Parameters.Add(new SQLiteParameter($"@colunm_{i}", fields_lst[i]));
                }
                query_sandbox += $"\r\n{query_init_data}";
                cmd_add.ExecuteNonQuery();
            }
        }
    }
}
