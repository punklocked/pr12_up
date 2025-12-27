using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace pr12_up
{
    public partial class Form1 : Form
    {
        string connection = @"Data Source=EthernetPC;Initial Catalog=LibraryDB;Integrated Security=True;Encrypt=False";
        public Form1()
        {
            InitializeComponent();
            LoadAuthors();
            LoadGenres();
            LoadPublishers();
            LoadBooks();
            LoadCombos();
        }

        // Загрузка авторов
        void LoadAuthors()
        {
            SqlConnection connect = new SqlConnection(connection);
            connect.Open();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Authors", connect);

            DataTable table = new DataTable();
            adapter.Fill(table);
            dataGridViewAuthors.DataSource = table;

            connect.Close();
        }

        // Загрузка жанров
        void LoadGenres()
        {
            SqlConnection connect = new SqlConnection(connection);
            connect.Open();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Genres", connect);

            DataTable table = new DataTable();
            adapter.Fill(table);
            dataGridViewGenres.DataSource = table;

            connect.Close();
        }

        // Загрузка издательств
        void LoadPublishers()
        {
            SqlConnection connect = new SqlConnection(connection);
            connect.Open();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Publishers", connect);

            DataTable table = new DataTable();
            adapter.Fill(table);
            dataGridViewPublishers.DataSource = table;

            connect.Close();
        }

        // Загрузка книг
        void LoadBooks()
        {
            SqlConnection connect = new SqlConnection(connection);
            connect.Open();

            string query = @"
            SELECT b.BookId, b.Title,
            a.FullName AS Author,
            g.Name AS Genre,
            p.Name AS Publisher,
            b.PublishYear,
            b.Copies
            FROM Books b
            JOIN Authors a ON b.AuthorId = a.AuthorId
            JOIN Genres g ON b.GenreId = g.GenreId
            JOIN Publishers p ON b.PublisherId = p.PublisherId";

            SqlDataAdapter adapter = new SqlDataAdapter(query, connect);
            DataTable table = new DataTable();

            adapter.Fill(table);
            dataGridViewBooks.DataSource = table;

            connect.Close();
        }

        // Загрузка элементов в ComboBox
        void LoadCombos()
        {
            SqlConnection connect = new SqlConnection(connection);
            connect.Open();

            SqlDataAdapter adapterAuthor = new SqlDataAdapter("SELECT AuthorId, FullName FROM Authors", connect);
            DataTable tableAuthor = new DataTable();
            adapterAuthor.Fill(tableAuthor);

            comboAuthor.DataSource = tableAuthor;
            comboAuthor.DisplayMember = "FullName";
            comboAuthor.ValueMember = "AuthorId";

            SqlDataAdapter adapterGenre = new SqlDataAdapter("SELECT GenreId, Name FROM Genres", connect);
            DataTable tableGenre = new DataTable();
            adapterGenre.Fill(tableGenre);

            comboGenre.DataSource = tableGenre;
            comboGenre.DisplayMember = "Name";
            comboGenre.ValueMember = "GenreId";

            SqlDataAdapter adapterGenreSearch = new SqlDataAdapter("SELECT Name FROM Genres", connect);
            DataTable tableGenreSearch = new DataTable();
            adapterGenreSearch.Fill(tableGenreSearch);

            comboGenreSearch.DataSource = tableGenreSearch;
            comboGenreSearch.DisplayMember = "Name";

            SqlDataAdapter adapterPub = new SqlDataAdapter("SELECT PublisherId, Name FROM Publishers", connect);
            DataTable tablePub = new DataTable();
            adapterPub.Fill(tablePub);

            comboPublisher.DataSource = tablePub;
            comboPublisher.DisplayMember = "Name";
            comboPublisher.ValueMember = "PublisherId";

            connect.Close();
        }

        // Добавление автора
        private void buttonAddAuthor_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(textBoxAuthorName.Text) || string.IsNullOrEmpty(textBoxBirthYear.Text))
            {
                MessageBox.Show("Все поля должны быть заполнены");
                return;
            }

            int birth;
            if (!int.TryParse(textBoxBirthYear.Text, out birth))
            {
                MessageBox.Show("Введено некорректное значение");
                return;
            }

            SqlConnection connect = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand("INSERT INTO Authors (FullName, BirthYear) VALUES (@n, @y)", connect);

            cmd.Parameters.AddWithValue("@n", textBoxAuthorName.Text);
            cmd.Parameters.AddWithValue("@y", birth);

            connect.Open();
            cmd.ExecuteNonQuery();
            connect.Close();

            LoadAuthors();
        }

        // Добавление жанра
        private void buttonAddGenre_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(textBoxGenre.Text))
            {
                MessageBox.Show("Все поля должны быть заполнены");
                return;
            }

            SqlConnection connect = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand("INSERT INTO Genres (Name) VALUES (@n)", connect);

            cmd.Parameters.AddWithValue("@n", textBoxGenre.Text);

            connect.Open();
            cmd.ExecuteNonQuery();
            connect.Close();

            LoadGenres();
        }

        // Добавление издательства
        private void buttonAddPublisher_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(textBoxPublisherName.Text) || string.IsNullOrEmpty(textBoxPublisherCity.Text))
            {
                MessageBox.Show("Все поля должны быть заполнены");
                return;
            }

            SqlConnection connect = new SqlConnection(connection);

            SqlCommand cmd = new SqlCommand("INSERT INTO Publishers (Name, City) VALUES (@n, @c)", connect);

            cmd.Parameters.AddWithValue("@n", textBoxPublisherName.Text);
            cmd.Parameters.AddWithValue("@c", textBoxPublisherCity.Text);

            connect.Open();
            cmd.ExecuteNonQuery();
            connect.Close();

            LoadPublishers();
        }

        // Добавление книги
        private void buttonAddBook_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(textBoxTitle.Text) || string.IsNullOrEmpty(textBoxYear.Text) || string.IsNullOrEmpty(textBoxCopies.Text))
            {
                MessageBox.Show("Все поля должны быть заполнены");
                return;
            }

            if (comboAuthor.SelectedIndex == -1 || comboGenre.SelectedIndex == -1 || comboPublisher.SelectedIndex == -1)
            {
                MessageBox.Show("Все значения должны быть выбраны");
                return;
            }

            int year; 
            int copies;
            if (!int.TryParse(textBoxYear.Text, out year) || !int.TryParse(textBoxCopies.Text, out copies))
            {
                MessageBox.Show("Введены некорректные значения");
                return;
            }

            SqlConnection connect = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(@"INSERT INTO Books(Title, AuthorId, GenreId, PublisherId, PublishYear, Copies) VALUES (@t, @a, @g, @p, @y, @c)", connect);

            cmd.Parameters.AddWithValue("@t", textBoxTitle.Text);
            cmd.Parameters.AddWithValue("@a", comboAuthor.SelectedValue);
            cmd.Parameters.AddWithValue("@g", comboGenre.SelectedValue);
            cmd.Parameters.AddWithValue("@p", comboPublisher.SelectedValue);
            cmd.Parameters.AddWithValue("@y", year);
            cmd.Parameters.AddWithValue("@c", copies);

            connect.Open();
            cmd.ExecuteNonQuery();
            connect.Close();

            LoadBooks();
        }

        // Удаление автора
        private void buttonDeleteAuthor_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridViewAuthors.CurrentRow.Cells["AuthorId"].Value);

            SqlConnection connect = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand("DELETE FROM Authors WHERE AuthorId = @id", connect);

            cmd.Parameters.AddWithValue("@id", id);

            connect.Open();
            cmd.ExecuteNonQuery();
            connect.Close();

            LoadAuthors();
        }

        // Удаление жанра
        private void buttonDeleteGenre_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridViewGenres.CurrentRow.Cells["GenreId"].Value);

            SqlConnection connect = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand("DELETE FROM Genres WHERE GenreId = @id", connect);

            cmd.Parameters.AddWithValue("@id", id);

            connect.Open();
            cmd.ExecuteNonQuery();
            connect.Close();

            LoadGenres();
        }

        // Удаление издательства
        private void buttonDeletePublisher_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridViewPublishers.CurrentRow.Cells["PublisherId"].Value);

            SqlConnection connect = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand("DELETE FROM Publishers WHERE PublisherId = @id", connect);

            cmd.Parameters.AddWithValue("@id", id);

            connect.Open();
            cmd.ExecuteNonQuery();
            connect.Close();

            LoadPublishers();
        }

        // Удаление книги
        private void buttonDeleteBook_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridViewBooks.CurrentRow.Cells["BookId"].Value);

            SqlConnection connect = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand("DELETE FROM Books WHERE BookId=@id", connect);

            cmd.Parameters.AddWithValue("@id", id);

            connect.Open();
            cmd.ExecuteNonQuery();
            connect.Close();

            LoadBooks();
        }

        // Выполнение выборки по запросу
        private void buttonQuery_Click(object sender, EventArgs e)
        {

            if (comboGenreSearch.SelectedIndex == -1)
            {
                MessageBox.Show("Все значения должны быть выбраны");
                return;
            }

            int year;
            if (!int.TryParse(textBoxYearSearch.Text, out year))
            {
                MessageBox.Show("Некорректно введены данные");
                return;
            }

            SqlConnection connect = new SqlConnection(connection);
            connect.Open();

            SqlCommand cmd = new SqlCommand(@"
            SELECT 
            b.Title AS [Название книги],
            a.FullName AS [Автор],
            g.Name AS [Жанр],
            p.Name AS [Издательство],
            b.PublishYear AS [Год издания],
            b.Copies AS [Экземпляры]
            FROM Books b
            JOIN Authors a ON b.AuthorId = a.AuthorId
            JOIN Genres g ON b.GenreId = g.GenreId
            JOIN Publishers p ON b.PublisherId = p.PublisherId
            WHERE g.Name = @genre
            AND b.PublishYear >= @year
            ORDER BY b.PublishYear DESC", connect);

            cmd.Parameters.AddWithValue("@genre", comboGenreSearch.Text);
            cmd.Parameters.AddWithValue("@year", year);

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);

            dataGridViewQuery.DataSource = table;

            connect.Close();
        }
    }
}
