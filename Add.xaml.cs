using System;
using System.Windows;
using ShootOnohov.Model; 

namespace ShootOnohov
{
    public partial class Add : Window
    {
        private DatabaseService db = new DatabaseService();
        private Tovar _editTovar = null; 

        public Add()
        {
            InitializeComponent();
            this.Title = "Добавление товара";
        }

        public Add(Tovar tovar)
        {
            InitializeComponent();
            this.Title = "Редактирование товара";
            _editTovar = tovar; 
            FillFields();       
        }

        private void FillFields()
        {
            if (_editTovar != null)
            {
                tbName.Text = _editTovar.Name;
                tbPrice.Text = _editTovar.Price.ToString();
                tbCountry.Text = _editTovar.Manufacturer;
                tbCategory.Text = _editTovar.Category;
                tbQuantity.Text = _editTovar.StockQuantity.ToString();
                tbDescription.Text = _editTovar.Description;
                tbPhoto.Text = _editTovar.Photo;
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text) || string.IsNullOrWhiteSpace(tbPrice.Text))
            {
                MessageBox.Show("Поля 'Название' и 'Цена' обязательны для заполнения!", "Внимание");
                return;
            }

            if (!decimal.TryParse(tbPrice.Text, out decimal price))
            {
                MessageBox.Show("Некорректный формат цены. Введите число.", "Ошибка");
                return;
            }

            if (!int.TryParse(tbQuantity.Text, out int quantity))
            {
                MessageBox.Show("Некорректный формат количества. Введите целое число.", "Ошибка");
                return;
            }

            try
            {               
                Tovar tovar = new Tovar
                {
                    Name = tbName.Text.Trim(),
                    Price = price,
                    Manufacturer = tbCountry.Text.Trim(), 
                    Category = tbCategory.Text.Trim(),
                    StockQuantity = quantity,
                    Description = tbDescription.Text.Trim(),
                    Photo = tbPhoto.Text.Trim()
                };

                if (_editTovar == null)
                {                 
                    db.AddTovar(tovar);
                    MessageBox.Show("Товар успешно добавлен!", "Успех");
                }
                else
                {
                   
                    tovar.Id = _editTovar.Id; 
                    db.UpdateTovar(tovar);
                    MessageBox.Show("Товар успешно обновлен!", "Успех");
                }

                Admin adm = new Admin();
                adm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка");
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Admin adm = new Admin();
            adm.Show();
            this.Close();
        }
    }
}