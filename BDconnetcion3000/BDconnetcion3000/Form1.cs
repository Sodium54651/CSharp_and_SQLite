using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BDconnetcion3000
{
    public partial class MainMenu : Form
    {


        //путь к БД
        string bdpath;
        //далеее подклчюаемся
        SQLiteConnection connection;

        private string typeTablet;

        public MainMenu(string rh)
        {
            InitializeComponent();

            typeTablet = rh;

            bdpath = "URI = file:BDLiteSQL.db";
            connection = new SQLiteConnection(bdpath);
        }

        private void button1_Click(object sender, EventArgs e)
        {

            //делаем запрос

            string sql = "";
            switch (typeTablet)
            {
                case "pip":
                    sql = "SELECT * FROM name_name";
                    break;

                case "num":
                    sql = "SELECT * FROM numka";
                    break;

                case "chek":
                    sql = "SELECT * FROM goal";
                    break;

                case "ords":
                    sql = "SELECT * FROM orders";
                    break;
            }

            //проверяем подключённый статус
            if (connection.State != ConnectionState.Open)
                connection.Open();

            //записываем запрос и подключаемую базу данных
            SQLiteCommand cmd = new SQLiteCommand(sql, connection);
            //выполняем чтрение строки с таой информации
            using (SQLiteDataReader dr = cmd.ExecuteReader())
            {
                //очищаем окошко на всякий
                sqlWindow.ColumnCount = 0;
                //присваиваем ему число колоночек
                sqlWindow.ColumnCount = dr.FieldCount;

                //подсчёт количества колоночек
                for (int rh = 0; rh < dr.FieldCount; rh++)
                {
                    sqlWindow.Columns[rh].HeaderText = dr.GetName(rh);
                }

                //начинаем с читывать и предавать их в массив а после в таблицу по строчно
                while (dr.Read())
                {
                    //читаем колличетсво строчек
                    string[] row = new string[dr.FieldCount];

                    for (int rh = 0; rh < dr.FieldCount; rh++)
                    {
                        row[rh] = dr.GetValue(rh).ToString();
                    }
                    sqlWindow.Rows.Add(row);
                }

            }


        }

        private void inserterBut_Click(object sender, EventArgs e)
        {
            //string sql = $"INSERT INTO \"main\".\"name_name\" " +
            //    $"(\"id_name\", \"first_name\", \"last_name\", \"age\")" +
            //    $" VALUES ({id.Text}, '{firstname.Text}', '{lastname.Text}', {age.Text})";


            string sql = "";
            switch (typeTablet)
            {
                case "pip":
                    sql = $"INSERT INTO \"main\".\"name_name\" (\"id_name\", \"first_name\", \"last_name\", \"age\") VALUES ({id.Text}, '{firstname.Text}', '{lastname.Text}', {age.Text})";
                    break;

                case "num":
                    sql = $"INSERT INTO \"main\".\"numka\" (\"id\", \"name\", \"cost\", \"sklad\") VALUES ({id.Text}, '{firstname.Text}', {lastname.Text}, {age.Text})";
                    break;

                case "chek":
                    sql = $"INSERT INTO \"main\".\"goal\" (\"id\", \"name\", \"rh\", \"sdf\") VALUES ({id.Text}, '{firstname.Text}', '{lastname.Text}', '{age.Text}')";
                    break;

                case "ords":
                    sql = $"INSERT INTO \"main\".\"orders\" (\"id\", \"name\", \"time\", \"goal\") VALUES ({id.Text}, '{firstname.Text}', '{lastname.Text}', '{age.Text}')";
                    break;
            }


            if (id.Text is "" || firstname.Text is "" || lastname.Text is "" || age.Text is "")
                MessageBox.Show("Не");
            else
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();

                //записываем запрос и подключаемую базу данных
                SQLiteCommand cmd = new SQLiteCommand(sql, connection);
                //выполняем чтрение строки с таой информации
                using (cmd.ExecuteReader())
                {

                }
                button1_Click(sender, e);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string sql = "";
            switch (typeTablet)
            {
                case "pip":
                    //DELETE FROM table_name WHERE column_name = value;
                    sql = $"DELETE FROM \"main\".\"name_name\" WHERE \"id_name\" = {id.Text}";
                    break;

                case "num":
                    sql = $"DELETE FROM \"main\".\"numka\" WHERE \"id\" = {id.Text}";
                    break;

                case "chek":
                    sql = $"DELETE FROM \"main\".\"goal\" WHERE \"id\" = {id.Text}";
                    break;

                case "ords":
                    sql = $"DELETE FROM \"main\".\"orders\" WHERE \"id\" = {id.Text}";
                    break;
            }


            if (id.Text is "")
                MessageBox.Show("Не");
            else
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();

                //записываем запрос и подключаемую базу данных
                SQLiteCommand cmd = new SQLiteCommand(sql, connection);
                //выполняем чтрение строки с таой информации
                using (cmd.ExecuteReader())
                {

                }
                button1_Click(sender, e);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string sql = "";
            switch (typeTablet)
            {
                case "pip":
                    //UPDATE table_name
                    //SET column1 = value1, column2 = value2
                    //WHERE condition;
                    sql = $"UPDATE \"main\".\"name_name\" " +
                        $"SET \"first_name\" = '{firstname.Text}', \"last_name\" = '{lastname.Text}', \"age\" = {age.Text} " +
                        $"WHERE \"id_name\" = {id.Text}";
                    break;

                case "num":
                    //sql = $"INSERT INTO \"main\".\"numka\" (\"id\", \"name\", \"cost\", \"sklad\") VALUES ({id.Text}, '{firstname.Text}', {lastname.Text}, {age.Text})";

                    sql = $"UPDATE \"main\".\"numka\" " +
                        $"SET \"name\" = '{firstname.Text}', \"cost\" = {lastname.Text}, \"sklad\" = {age.Text} " +
                        $"WHERE \"id\" = {id.Text}";
                    break;

                case "chek":
                    //sql = $"INSERT INTO \"main\".\"goal\" (\"id\", \"name\", \"rh\", \"sdf\") VALUES ({id.Text}, '{firstname.Text}', '{lastname.Text}', '{age.Text}')";

                    sql = $"UPDATE \"main\".\"goal\" " +
                        $"SET \"name\" = '{firstname.Text}', \"rh\" = '{lastname.Text}', \"sdf\" = '{age.Text}' " +
                        $"WHERE \"id\" = {id.Text}";
                    break;

                case "ords":
                    sql = $"INSERT INTO \"main\".\"orders\" (\"id\", \"name\", \"time\", \"goal\") VALUES ({id.Text}, '{firstname.Text}', '{lastname.Text}', '{age.Text}')";

                    sql = $"UPDATE \"orders\" " +
                      $"SET \"name\" = '{firstname.Text}', \"time\" = '{lastname.Text}', \"goal\" = '{age.Text}' " +
                      $"WHERE \"id\" = {id.Text}";
                    break;
            }


            if (id.Text is "")
                MessageBox.Show("Не");
            else
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();

                //записываем запрос и подключаемую базу данных
                SQLiteCommand cmd = new SQLiteCommand(sql, connection);
                //выполняем чтрение строки с таой информации
                using (cmd.ExecuteReader())
                {

                }
                button1_Click(sender, e);
            }
        }









    }
}
