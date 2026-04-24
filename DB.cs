using Microsoft.Data.SqlClient;
using WinFormsApp1;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1
{
    internal class DBconnect
    {
        string? textLog;

        string connectionDBString = @"Server=.\SQLEXPRESS;Database=School;Trusted_Connection=True;TrustServerCertificate=True;";

        public DBconnect()
        {
        }

        public void GetPerson(DataGridView grid)
        {
            string sqlExpression = $"SELECT [Id] ,[FIO] ,[Addres] ,[Age] ,[AccessLevelId] FROM [School].[dbo].[Person]";
            Logger logger = new Logger();//логирование

            using (SqlConnection sqlConnection = new SqlConnection(connectionDBString))
            {
                try
                {
                    sqlConnection.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sqlExpression, sqlConnection))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        grid.DataSource = dt;

                        textLog = $"Выполнено подключение к БД с параметрами {connectionDBString} \n Выполнен скрипт - {sqlExpression}";

                        logger.WriteLogSql(textLog);

                    }
                }
                catch (Exception ex)
                {

                    textLog = $"Просмотр данных в БД завершён с ошибкой:\n {ex.Message}.\n Параметры {connectionDBString}\n скрипт - {sqlExpression}";

                    logger.WriteLogSql(textLog);

                }
                finally
                {
                    //Надо бы и подключение к БД логировать


                    sqlConnection.Close();

                    textLog = $"Подключение к {connectionDBString} закрыто...";
                    logger.WriteLogSql(textLog);

                }

            }
        }

        public void GetAccess(System.Windows.Forms.ComboBox comboBox)
        {
            string sqlExpression = $"SELECT [Id] ,[AccessLevel] ,[Name] FROM [School].[dbo].[accessLevel] where Deleted is null";
            Logger logger = new Logger();//логирование

            using (SqlConnection sqlConnection = new SqlConnection(connectionDBString))
            {
                try
                {
                    sqlConnection.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sqlExpression, sqlConnection))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        comboBox.DataSource = dt;
                        comboBox.DisplayMember = "Name";
                        comboBox.ValueMember = "Id";

                    }
                }
                catch (Exception ex)
                {

                    textLog = $"Просмотр данных в БД завершён с ошибкой:\n {ex.Message}.\n Параметры {connectionDBString}\n скрипт - {sqlExpression}";

                    logger.WriteLogSql(textLog);

                }
                finally
                {
                    //Надо бы и подключение к БД логировать


                    sqlConnection.Close();

                    textLog = $"Подключение к {connectionDBString} закрыто...";
                    logger.WriteLogSql(textLog);

                }

            }
        }

        public void InsertedPerson(Person person)
        {
            string sqlExpression = $"insert into [School].[dbo].[Person] (fio, Addres, age, [AccessLevelId]) values (@fio, @Addres,@age, @AccessLevelId)";
            Logger logger = new Logger();//логирование

                using (SqlConnection sqlConnection = new SqlConnection(connectionDBString))
                {
                    try
                    {
                        using (SqlCommand sqlCommand = new SqlCommand(sqlExpression, sqlConnection))
                        {
                            sqlConnection.Open();
                            sqlCommand.Parameters.AddWithValue("@fio", person.Fio);
                            sqlCommand.Parameters.AddWithValue("@Addres", person.Addres);
                            sqlCommand.Parameters.AddWithValue("@age", person.Age);
                            sqlCommand.Parameters.AddWithValue("@AccessLevelId", person.AccessLevelId);
                            int number = sqlCommand.ExecuteNonQuery();

                            textLog = $"Добавлено объектов: {number}";
                            logger.WriteLogSql(textLog);
                        }

                    }
                    catch (Exception ex)
                    {

                        textLog = $"SQL ошибка при вставке: {ex.Message}";
                        logger.WriteLogSql(textLog);
                        throw; // ❗ ПРОБРОСИТЬ ОШИБКУ!

                    }
                }
            
        }
    }
    
}
