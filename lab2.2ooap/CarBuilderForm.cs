using System;
using System.Drawing;
using System.Windows.Forms;

namespace lab2._1ooap // УВАГА: перевір, що тут назва твого проєкту (на скріншоті було lab2.2ooap)
{
    // ============================================================
    //  ПРОДУКТ
    // ============================================================
    public class Car
    {
        public string Trim { get; set; }
        public string EngineType { get; set; }
        public double EngineVolume { get; set; }
        public bool ABS { get; set; }
        public bool ESP { get; set; }
        public int Airbags { get; set; }
        public bool BoardComputer { get; set; }
        public string Climate { get; set; }
        public string Upholstery { get; set; }
        public decimal Price { get; set; }
    }

    // ============================================================
    //  АБСТРАКТНИЙ БУДІВЕЛЬНИК
    // ============================================================
    public abstract class CarBuilder
    {
        protected Car Car { get; private set; }
        public void CreateNewCar() => Car = new Car();
        public Car GetCar() => Car;

        public abstract void SetTrim();
        public abstract void SetEngine();
        public abstract void SetSafetySystems();
        public abstract void SetComfort();
        public abstract void SetInterior();
        public abstract void SetPrice();
    }

    // ============================================================
    //  КОНКРЕТНІ БУДІВЕЛЬНИКИ
    // ============================================================
    public class BaseBuilder : CarBuilder
    {
        public override void SetTrim() { Car.Trim = "Base"; }
        public override void SetEngine() { Car.EngineType = "Бензиновий"; Car.EngineVolume = 1.6; }
        public override void SetSafetySystems() { Car.ABS = true; Car.ESP = false; Car.Airbags = 2; }
        public override void SetComfort() { Car.BoardComputer = false; Car.Climate = "Кондиціонер"; }
        public override void SetInterior() { Car.Upholstery = "Тканина"; }
        public override void SetPrice() { Car.Price = 520_000m; }
    }

    public class ComfortBuilder : CarBuilder
    {
        public override void SetTrim() { Car.Trim = "Comfort"; }
        public override void SetEngine() { Car.EngineType = "Дизельний"; Car.EngineVolume = 2.0; }
        public override void SetSafetySystems() { Car.ABS = true; Car.ESP = true; Car.Airbags = 4; }
        public override void SetComfort() { Car.BoardComputer = true; Car.Climate = "Клімат-контроль"; }
        public override void SetInterior() { Car.Upholstery = "Комбінована"; }
        public override void SetPrice() { Car.Price = 680_000m; }
    }

    public class SportBuilder : CarBuilder
    {
        public override void SetTrim() { Car.Trim = "Sport"; }
        public override void SetEngine() { Car.EngineType = "Бензиновий турбо"; Car.EngineVolume = 2.0; }
        public override void SetSafetySystems() { Car.ABS = true; Car.ESP = true; Car.Airbags = 6; }
        public override void SetComfort() { Car.BoardComputer = true; Car.Climate = "Клімат-контроль"; }
        public override void SetInterior() { Car.Upholstery = "Спортивна шкіра"; }
        public override void SetPrice() { Car.Price = 890_000m; }
    }

    public class PremiumBuilder : CarBuilder
    {
        public override void SetTrim() { Car.Trim = "Premium"; }
        public override void SetEngine() { Car.EngineType = "Дизельний турбо"; Car.EngineVolume = 2.5; }
        public override void SetSafetySystems() { Car.ABS = true; Car.ESP = true; Car.Airbags = 8; }
        public override void SetComfort() { Car.BoardComputer = true; Car.Climate = "Клімат-контроль 4-зонний"; }
        public override void SetInterior() { Car.Upholstery = "Шкіра Nappa"; }
        public override void SetPrice() { Car.Price = 1_150_000m; }
    }

    // ============================================================
    //  ДИРЕКТОР
    // ============================================================
    public class CarDealer
    {
        private CarBuilder _builder;
        public void SetBuilder(CarBuilder builder) => _builder = builder;

        public Car Construct()
        {
            _builder.CreateNewCar();
            _builder.SetTrim();
            _builder.SetEngine();
            _builder.SetSafetySystems();
            _builder.SetComfort();
            _builder.SetInterior();
            _builder.SetPrice();
            return _builder.GetCar();
        }
    }

    // ============================================================
    //  ФОРМА
    // ============================================================
    public class CarBuilderForm : Form
    {
        private ComboBox _combo;
        private DataGridView _grid;
        private Label _lblPrice;

        public CarBuilderForm()
        {
            Text = "Автосалон — Builder";
            Width = 800;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;

            var lblTitle = new Label
            {
                Text = "Оберіть комплектацію автомобіля",
                Left = 20,
                Top = 10,
                Width = 740,
                Height = 30,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _combo = new ComboBox
            {
                Left = 250,
                Top = 55,
                Width = 200,
                Height = 30,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11)
            };
            _combo.Items.AddRange(new object[] { "Base", "Comfort", "Sport", "Premium" });
            _combo.SelectedIndex = 0;

            var btn = new Button
            {
                Text = "Показати",
                Left = 460,
                Top = 53,
                Width = 120,
                Height = 32,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.LightSkyBlue
            };

            _grid = new DataGridView
            {
                Left = 20,
                Top = 100,
                Width = 740,
                Height = 400,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 10),
                ColumnHeadersHeight = 35,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            _grid.Columns.Add("Param", "Характеристика");
            _grid.Columns.Add("Value", "Значення");
            _grid.Columns["Param"].DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            _lblPrice = new Label
            {
                Left = 20,
                Top = 510,
                Width = 740,
                Height = 40,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.DarkRed,
                TextAlign = ContentAlignment.MiddleCenter
            };

            btn.Click += (s, e) => ShowCar(_combo.SelectedItem.ToString());

            Controls.Add(lblTitle);
            Controls.Add(_combo);
            Controls.Add(btn);
            Controls.Add(_grid);
            Controls.Add(_lblPrice);

            // Показати одразу першу комплектацію при запуску
            ShowCar("Base");
        }

        private void ShowCar(string name)
        {
            // Використовуємо класичний switch для сумісності зі старими версіями C#
            CarBuilder builder;
            switch (name)
            {
                case "Comfort":
                    builder = new ComfortBuilder();
                    break;
                case "Sport":
                    builder = new SportBuilder();
                    break;
                case "Premium":
                    builder = new PremiumBuilder();
                    break;
                case "Base":
                default:
                    builder = new BaseBuilder();
                    break;
            }

            var dealer = new CarDealer();
            dealer.SetBuilder(builder);
            Car car = dealer.Construct();

            _grid.Rows.Clear();
            _grid.Rows.Add("Комплектація", car.Trim);
            _grid.Rows.Add("Тип двигуна", car.EngineType);
            _grid.Rows.Add("Об'єм двигуна", $"{car.EngineVolume} л");
            _grid.Rows.Add("ABS", car.ABS ? "так" : "ні");
            _grid.Rows.Add("ESP", car.ESP ? "так" : "ні");
            _grid.Rows.Add("Подушок безпеки", car.Airbags);
            _grid.Rows.Add("Бортовий комп'ютер", car.BoardComputer ? "так" : "ні");
            _grid.Rows.Add("Клімат", car.Climate);
            _grid.Rows.Add("Обшивка салону", car.Upholstery);

            _lblPrice.Text = $"Вартість: {car.Price:N0} грн";
        }
    }
}