using System;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class AddEditForm : Form
    {
        public Book Book { get; private set; }

        public AddEditForm()
        {
            InitializeComponent();
            this.Text = "Добавить книгу";
            Book = new Book();
        }

        public AddEditForm(Book bookToEdit)
        {
            InitializeComponent();
            this.Text = "Редактировать книгу";

            Book = new Book
            {
                Id = bookToEdit.Id,
                Title = bookToEdit.Title,
                Author = bookToEdit.Author,
                Year = bookToEdit.Year,
                Genre = bookToEdit.Genre
            };

            txtTitle.Text = Book.Title;
            txtAuthor.Text = Book.Author;
            txtYear.Text = Book.Year.ToString();
            txtGenre.Text = Book.Genre;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtAuthor.Text) ||
                string.IsNullOrWhiteSpace(txtYear.Text) ||
                string.IsNullOrWhiteSpace(txtGenre.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtYear.Text, out int year) || year < 1500 || year > 2025)
            {
                MessageBox.Show("Введите корректный год издания (от 1500 до 2025).", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Book.Title = txtTitle.Text.Trim();
            Book.Author = txtAuthor.Text.Trim();
            Book.Year = year;
            Book.Genre = txtGenre.Text.Trim();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
