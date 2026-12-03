using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class MainForm : Form
    {
        private BindingList<Book> books = new BindingList<Book>();
        private int nextId = 1;
        private readonly string filePath = "books.json";

        public MainForm()
        {
            InitializeComponent();
            LoadBooks();
            UpdateBookGrid();
        }

        private void SaveBooks()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string json = JsonSerializer.Serialize(books, options);
            File.WriteAllText(filePath, json);
        }

        private void LoadBooks()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                var loadedBooks = JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
                books = new BindingList<Book>(loadedBooks);

                if (books.Any())
                {
                    nextId = books.Max(b => b.Id) + 1;
                }
            }
        }

        private void UpdateBookGrid()
        {
            if (dataGridViewBooks.DataSource == null)
            {
                dataGridViewBooks.DataSource = books;
            }

            if (dataGridViewBooks.Columns["Id"] is DataGridViewColumn idCol)
            {
                idCol.HeaderText = "№";
                idCol.FillWeight = 25;
            }
            if (dataGridViewBooks.Columns["Title"] is DataGridViewColumn titleCol)
                titleCol.HeaderText = "Название";
            if (dataGridViewBooks.Columns["Author"] is DataGridViewColumn authorCol)
                authorCol.HeaderText = "Автор";
            if (dataGridViewBooks.Columns["Year"] is DataGridViewColumn yearCol)
            {
                yearCol.HeaderText = "Год издания";
                yearCol.FillWeight = 45;
            }
            if (dataGridViewBooks.Columns["Genre"] is DataGridViewColumn genreCol)
                genreCol.HeaderText = "Жанр";

            dataGridViewBooks.ClearSelection();
        }

        private Book? GetSelectedBook()
        {
            if (dataGridViewBooks.SelectedRows.Count > 0)
            {
                return dataGridViewBooks.SelectedRows[0].DataBoundItem as Book;
            }
            if (dataGridViewBooks.CurrentRow != null && dataGridViewBooks.CurrentRow.Index >= 0)
            {
                return dataGridViewBooks.CurrentRow.DataBoundItem as Book;
            }
            return null;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                var newBook = addForm.Book;
                newBook.Id = nextId++;
                books.Add(newBook);
                SaveBooks();
                UpdateBookGrid();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var selectedBook = GetSelectedBook();
            if (selectedBook == null)
            {
                MessageBox.Show("Выберите книгу для редактирования.");
                return;
            }

            var editForm = new AddEditForm(selectedBook);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                for (int i = 0; i < books.Count; i++)
                {
                    if (books[i].Id == selectedBook.Id)
                    {
                        books[i] = editForm.Book;
                        break;
                    }
                }
                SaveBooks();
                UpdateBookGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var selectedBook = GetSelectedBook();
            if (selectedBook == null)
            {
                MessageBox.Show("Выберите книгу для удаления.");
                return;
            }

            var result = MessageBox.Show($"Удалить книгу «{selectedBook.Title}»?", "Подтверждение удаления", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                books.Remove(selectedBook);

                if (books.Count == 0)
                {
                    nextId = 1;
                }

                SaveBooks();
                UpdateBookGrid();
            }
        }
    }
}
