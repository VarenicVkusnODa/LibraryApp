using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class MainForm : Form
    {
        private List<Book> books = new List<Book>();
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
                books = JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();

                if (books.Any())
                {
                    nextId = books.Max(b => b.Id) + 1;
                }
            }
        }

        private void UpdateBookGrid()
        {
            dataGridViewBooks.DataSource = null;
            dataGridViewBooks.DataSource = books;

            if (dataGridViewBooks.Columns["Id"] != null)
            {
                dataGridViewBooks.Columns["Id"].HeaderText = "№";
                dataGridViewBooks.Columns["Id"].FillWeight = 25;
            }
            if (dataGridViewBooks.Columns["Title"] != null)
                dataGridViewBooks.Columns["Title"].HeaderText = "Название";
            if (dataGridViewBooks.Columns["Author"] != null)
                dataGridViewBooks.Columns["Author"].HeaderText = "Автор";
            if (dataGridViewBooks.Columns["Year"] != null)
            {
                dataGridViewBooks.Columns["Year"].HeaderText = "Год издания";
                dataGridViewBooks.Columns["Year"].FillWeight = 45;
            }
            if (dataGridViewBooks.Columns["Genre"] != null)
                dataGridViewBooks.Columns["Genre"].HeaderText = "Жанр";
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
            if (dataGridViewBooks.CurrentRow?.DataBoundItem is not Book selectedBook)
            {
                MessageBox.Show("Выберите книгу для редактирования.");
                return;
            }

            var editForm = new AddEditForm(selectedBook);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                var index = books.FindIndex(b => b.Id == selectedBook.Id);
                books[index] = editForm.Book;
                SaveBooks();
                UpdateBookGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.CurrentRow?.DataBoundItem is not Book selectedBook)
            {
                MessageBox.Show("Выберите книгу для удаления.");
                return;
            }

            var result = MessageBox.Show($"Удалить книгу «{selectedBook.Title}»?", "Подтверждение удаления", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                books.Remove(selectedBook);
                SaveBooks();
                UpdateBookGrid();
            }
        }
    }
}